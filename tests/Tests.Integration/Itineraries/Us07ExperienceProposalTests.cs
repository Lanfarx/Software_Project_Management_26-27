using System.Net;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using TouristItineraries.Api.Auth;
using TouristItineraries.Application.Experiences;
using TouristItineraries.Application.Itineraries;
using TouristItineraries.Domain.Experiences;
using TouristItineraries.Infrastructure.Persistence;
using TouristItineraries.Tests.Integration.Fixtures;
using Xunit;

namespace TouristItineraries.Tests.Integration.Itineraries;

[Collection("Postgres")]
[Trait("Story", "US07")]
public sealed class Us07ExperienceProposalTests(PostgresApiFixture fixture) : IAsyncLifetime
{
    public Task InitializeAsync() => fixture.ResetDatabaseAsync();
    public Task DisposeAsync() => Task.CompletedTask;

    [Fact]
    [Trait("AC", "AC01")]
    public async Task US07_AC01_OperatorBrowses_ReturnsOpenItinerariesAndOrderedSegments()
    {
        using var editor = fixture.CreateClientWithHeaders("editor", "Editor");
        using var economicOperator = Operator();
        var opened = await PublishedAsync(editor, open: true);
        var closed = await PublishedAsync(editor, open: false);

        var list = await economicOperator.GetFromJsonAsync<PublishedItinerarySummary[]>("/api/operator/itineraries");
        var detail = await economicOperator.GetFromJsonAsync<PublishedItineraryDetailResponse>(
            $"/api/operator/itineraries/{opened.Id}");

        list.Should().ContainSingle().Which.Id.Should().Be(opened.Id);
        detail!.Segments.Should().Equal(opened.Segments);
        using var unavailable = await economicOperator.GetAsync($"/api/operator/itineraries/{closed.Id}");
        await AssertProblemAsync(unavailable, HttpStatusCode.Conflict, "itinerary.participation_closed");
    }

    [Theory]
    [InlineData(null, "Operator", HttpStatusCode.Unauthorized, "auth.unauthorized")]
    [InlineData("operator", null, HttpStatusCode.Unauthorized, "auth.unauthorized")]
    [InlineData("operator", "Editor", HttpStatusCode.Forbidden, "auth.forbidden")]
    [Trait("AC", "AC01")]
    public async Task US07_AC01_InvalidOperatorHeaders_RejectsBrowsingAndSubmitting(
        string? identity, string? role, HttpStatusCode status, string error)
    {
        using var editor = fixture.CreateClientWithHeaders("editor", "Editor");
        using var invalid = Operator(identity, role);
        var itinerary = await PublishedAsync(editor, open: true);

        using var browse = await invalid.GetAsync("/api/operator/itineraries");
        using var submit = await invalid.PostAsJsonAsync(SubmitPath(itinerary.Id), Request(itinerary));

        await AssertProblemAsync(browse, status, error);
        await AssertProblemAsync(submit, status, error);
        (await CountAsync()).Should().Be(0);
    }

    [Fact]
    [Trait("AC", "AC02")]
    public async Task US07_AC02_ValidLocationAndSegment_AreReadBack()
    {
        using var editor = fixture.CreateClientWithHeaders("editor", "Editor");
        using var economicOperator = Operator();
        var itinerary = await PublishedAsync(editor, open: true);
        var request = Request(itinerary);
        var created = await SubmitAsync(economicOperator, itinerary.Id, request);

        var saved = await economicOperator.GetFromJsonAsync<ProposalResponse>($"/api/operator/proposals/{created.Experience.Id}");

        saved!.Experience.Should().BeEquivalentTo(created.Experience);
        saved.Experience.FromStopId.Should().Be(request.FromStopId);
        saved.Experience.ToStopId.Should().Be(request.ToStopId);
        saved.Experience.Title.Should().Be(request.Title);
        saved.Experience.Description.Should().Be(request.Description);
        saved.Experience.LocationLabel.Should().Be(request.LocationLabel);
        saved.Experience.Latitude.Should().Be(request.Latitude!.Value);
        saved.Experience.Longitude.Should().Be(request.Longitude!.Value);
    }

    [Fact]
    [Trait("AC", "AC02")]
    public async Task US07_AC02_ReversedSkippedOrForeignStopPairs_AreRejected()
    {
        using var editor = fixture.CreateClientWithHeaders("editor", "Editor");
        using var economicOperator = Operator();
        var itinerary = await PublishedAsync(editor, open: true);
        var other = await PublishedAsync(editor, open: true);
        var valid = Request(itinerary);
        SubmitProposalRequest[] invalid =
        [
            valid with { ToStopId = itinerary.Stops[2].Id },
            valid with { FromStopId = valid.ToStopId, ToStopId = valid.FromStopId },
            valid with { ToStopId = other.Stops[1].Id },
            valid with { ToStopId = valid.FromStopId }
        ];

        foreach (var request in invalid)
        {
            using var response = await economicOperator.PostAsJsonAsync(SubmitPath(itinerary.Id), request);
            await AssertProblemAsync(response, HttpStatusCode.BadRequest, "proposal.segment.invalid");
        }

        (await CountAsync()).Should().Be(0);
    }

    [Theory]
    [InlineData("Free", null, 0)]
    [InlineData("Paid", 19, 19)]
    [Trait("AC", "AC03")]
    public async Task US07_AC03_FreeOrPaidPrice_PersistsAndReturnsTheCost(string pricing, int? price, int expected)
    {
        using var editor = fixture.CreateClientWithHeaders("editor", "Editor");
        using var economicOperator = Operator();
        var itinerary = await PublishedAsync(editor, open: true);

        var created = await SubmitAsync(economicOperator, itinerary.Id, Request(itinerary) with { Pricing = pricing, PriceEur = price });
        var saved = await economicOperator.GetFromJsonAsync<ProposalResponse>($"/api/operator/proposals/{created.Experience.Id}");

        created.Experience.PriceEur.Should().Be(expected);
        saved!.Experience.PriceEur.Should().Be(expected);
        saved.Experience.Pricing.Should().Be(pricing);
    }

    [Theory]
    [InlineData(-5)]
    [InlineData(0)]
    [InlineData(null)]
    [Trait("AC", "AC04")]
    public async Task US07_AC04_PaidPriceNotPositive_ReturnsFieldErrorWithoutSaving(int? price)
    {
        using var editor = fixture.CreateClientWithHeaders("editor", "Editor");
        using var economicOperator = Operator();
        var itinerary = await PublishedAsync(editor, open: true);

        using var response = await economicOperator.PostAsJsonAsync(
            SubmitPath(itinerary.Id), Request(itinerary) with { Pricing = "Paid", PriceEur = price });

        await AssertProblemAsync(response, HttpStatusCode.BadRequest, "proposal.priceEur.invalid");
        (await CountAsync()).Should().Be(0);
    }

    [Theory]
    [InlineData("invalid")]
    [InlineData("12.50")]
    [Trait("AC", "AC04")]
    public async Task US07_AC04_StringAmount_IsRejectedWithoutSaving(string amount)
    {
        using var editor = fixture.CreateClientWithHeaders("editor", "Editor");
        using var economicOperator = Operator();
        var itinerary = await PublishedAsync(editor, open: true);
        var json = JsonSerializer.Serialize(new
        {
            fromStopId = itinerary.Stops[0].Id, toStopId = itinerary.Stops[1].Id,
            title = "Tour", description = "Abbey", latitude = 43, longitude = 13, pricing = "Paid", priceEur = amount
        });
        using var content = new StringContent(json, Encoding.UTF8, "application/json");
        using var response = await economicOperator.PostAsync(SubmitPath(itinerary.Id), content);

        var problem = await AssertProblemAsync(response, HttpStatusCode.BadRequest, "request.invalid_json");
        problem.GetProperty("errors")[0].GetProperty("field").GetString().Should().Be("$.priceEur");
        (await CountAsync()).Should().Be(0);
    }

    [Fact]
    [Trait("AC", "AC05")]
    public async Task US07_AC05_ValidScheduleAndDuration_AreReadBackInOrder()
    {
        using var editor = fixture.CreateClientWithHeaders("editor", "Editor");
        using var economicOperator = Operator();
        var itinerary = await PublishedAsync(editor, open: true);
        var morning = new TimeOnly(9, 0);
        var noon = new TimeOnly(12, 0);
        WeeklyTimeSlotRequest[] slots = [new("Friday", morning, noon), new("Monday", morning, noon)];

        var created = await SubmitAsync(economicOperator, itinerary.Id, Request(itinerary) with
        {
            Schedule = slots, DurationMinutes = 90
        });
        var saved = await economicOperator.GetFromJsonAsync<ProposalResponse>($"/api/operator/proposals/{created.Experience.Id}");

        saved!.Experience.DurationMinutes.Should().Be(90);
        saved.Experience.Schedule.Should().Equal(new WeeklyTimeSlotResponse("Monday", morning, noon),
            new WeeklyTimeSlotResponse("Friday", morning, noon));
    }

    [Theory]
    [InlineData("Monday", 10, 10)]
    [InlineData("Monday", 10, 9)]
    [InlineData("Monday", 10, 12)]
    [InlineData("1", 10, 12)]
    [Trait("AC", "AC05")]
    public async Task US07_AC05_InvalidTimeSlots_ReturnsScheduleError(string day, int start, int end)
    {
        using var editor = fixture.CreateClientWithHeaders("editor", "Editor");
        using var economicOperator = Operator();
        var itinerary = await PublishedAsync(editor, open: true);
        var request = Request(itinerary) with
        {
            Schedule = [new("Monday", new TimeOnly(9, 0), new TimeOnly(11, 0)), new(day, new TimeOnly(start, 0), new TimeOnly(end, 0))]
        };

        using var response = await economicOperator.PostAsJsonAsync(SubmitPath(itinerary.Id), request);

        await AssertProblemAsync(response, HttpStatusCode.BadRequest, "proposal.schedule.invalid");
        (await CountAsync()).Should().Be(0);
    }

    [Fact]
    [Trait("AC", "AC06")]
    public async Task US07_AC06_Submission_PersistsPendingForTheCaller()
    {
        using var editor = fixture.CreateClientWithHeaders("editor", "Editor");
        using var economicOperator = Operator();
        using var other = Operator("other");
        var itinerary = await PublishedAsync(editor, open: true);
        var created = await SubmitAsync(economicOperator, itinerary.Id, Request(itinerary));
        var path = $"/api/operator/proposals/{created.Experience.Id}";

        var saved = await economicOperator.GetFromJsonAsync<ProposalResponse>(path);
        saved!.Status.Should().Be("PendingApproval");
        saved.OperatorId.Should().Be("operator");
        saved.ItineraryId.Should().Be(itinerary.Id);
        (await CountAsync()).Should().Be(1);
        using var forbidden = await other.GetAsync(path);
        await AssertProblemAsync(forbidden, HttpStatusCode.Forbidden, "proposal.forbidden");
    }

    [Fact]
    [Trait("AC", "AC07")]
    public async Task US07_AC07_InvalidProposal_ListsFieldErrorsAndSavesNothing()
    {
        using var editor = fixture.CreateClientWithHeaders("editor", "Editor");
        using var economicOperator = Operator();
        var itinerary = await PublishedAsync(editor, open: true);
        var request = Request(itinerary) with
        {
            Title = " ", Description = null, Latitude = 91, Longitude = null, PriceEur = 1, DurationMinutes = 0
        };
        using var response = await economicOperator.PostAsJsonAsync(SubmitPath(itinerary.Id), request);

        await AssertProblemAsync(response, HttpStatusCode.BadRequest, "proposal.title.required",
            "proposal.description.required", "proposal.latitude.out_of_range", "proposal.longitude.required",
            "proposal.priceEur.invalid", "proposal.durationMinutes.invalid");
        (await CountAsync()).Should().Be(0);
    }

    [Fact]
    [Trait("AC", "AC08")]
    [Trait("Story", "US06")]
    [Trait("AC", "AC02")]
    [Trait("AC", "AC03")]
    public async Task US07_AC08_OpenThenClose_SubmitsOnceAndExplainsRejection()
    {
        using var editor = fixture.CreateClientWithHeaders("editor", "Editor");
        using var economicOperator = Operator();
        var itinerary = await PublishedAsync(editor, open: false);
        var request = Request(itinerary);
        await ParticipationAsync(editor, itinerary.Id, "Open");

        await SubmitAsync(economicOperator, itinerary.Id, request);
        await ParticipationAsync(editor, itinerary.Id, "Closed");
        using var response = await economicOperator.PostAsJsonAsync(SubmitPath(itinerary.Id), request);

        var problem = await AssertProblemAsync(response, HttpStatusCode.Conflict, "itinerary.participation_closed");
        problem.GetProperty("detail").GetString().Should().Contain("Participation is closed");
        (await CountAsync()).Should().Be(1);
    }

    [Fact]
    [Trait("AC", "AC08")]
    public async Task US07_AC08_StaleOpenRead_StoreRechecksParticipationBeforeSaving()
    {
        using var editor = fixture.CreateClientWithHeaders("editor", "Editor");
        var itinerary = await PublishedAsync(editor, open: true);
        using var scope = fixture.Services.CreateScope();
        var itineraryStore = scope.ServiceProvider.GetRequiredService<IItineraryStore>();
        var store = scope.ServiceProvider.GetRequiredService<IProposalStore>();
        var openSnapshot = (await itineraryStore.FindByIdAsync(itinerary.Id, default))!;
        var proposal = ExperienceProposal.Create(openSnapshot, itinerary.Stops[0].Id, itinerary.Stops[1].Id,
            "operator", new ExperienceDetails("Tour", "Abbey", null, 43, 13, ExperiencePricing.Free, null, null, []),
            DateTimeOffset.UtcNow).Value;
        await ParticipationAsync(editor, itinerary.Id, "Closed");

        var result = await store.AddWhileParticipationOpenAsync(proposal, default);

        result.Errors.Should().ContainSingle().Which.Code.Should().Be("itinerary.participation_closed");
        (await CountAsync()).Should().Be(0);
    }

    [Fact]
    [Trait("AC", "AC09")]
    public async Task US07_AC09_TouristDetail_OnlyExposesApprovedProposalsAndTheirDetails()
    {
        using var editor = fixture.CreateClientWithHeaders("editor", "Editor");
        using var economicOperator = Operator();
        using var tourist = fixture.CreateClient();
        var itinerary = await PublishedAsync(editor, open: true);
        var request = Request(itinerary) with
        {
            Pricing = "Paid", PriceEur = 12.50m, DurationMinutes = 45,
            Schedule = [new("Monday", new TimeOnly(9, 30), new TimeOnly(10, 30))]
        };
        var approved = await SubmitAsync(economicOperator, itinerary.Id, request);
        await SeedStatusAsync(approved.Experience.Id, ProposalStatus.Approved);
        foreach (var status in new[] { ProposalStatus.PendingApproval, ProposalStatus.Rejected, ProposalStatus.Withdrawn })
        {
            var other = await SubmitAsync(economicOperator, itinerary.Id, request);
            await SeedStatusAsync(other.Experience.Id, status);
        }
        var anotherItinerary = await PublishedAsync(editor, open: true);
        var unrelated = await SubmitAsync(economicOperator, anotherItinerary.Id, Request(anotherItinerary));
        await SeedStatusAsync(unrelated.Experience.Id, ProposalStatus.Approved);

        var detail = await tourist.GetFromJsonAsync<PublishedItineraryDetailResponse>($"/api/itineraries/{itinerary.Id}");

        detail!.Experiences.Should().ContainSingle().Which.Should().BeEquivalentTo(approved.Experience);
    }

    [Fact]
    [Trait("AC", "AC10")]
    public async Task US07_AC10_ApprovedPriceChange_RequiresOwnerAndReturnsToPending()
    {
        using var editor = fixture.CreateClientWithHeaders("editor", "Editor");
        using var economicOperator = Operator();
        using var other = Operator("other");
        using var tourist = fixture.CreateClient();
        var itinerary = await PublishedAsync(editor, open: true);
        var created = await SubmitAsync(economicOperator, itinerary.Id, Request(itinerary) with { Pricing = "Paid", PriceEur = 10 });
        await SeedStatusAsync(created.Experience.Id, ProposalStatus.Approved);
        var path = $"/api/operator/proposals/{created.Experience.Id}";
        var change = new ChangeProposalPriceRequest("Paid", 12.50m);

        using var forbidden = await other.PutAsJsonAsync($"{path}/price", change);
        await AssertProblemAsync(forbidden, HttpStatusCode.Forbidden, "proposal.forbidden");
        using var noop = await economicOperator.PutAsJsonAsync($"{path}/price", new ChangeProposalPriceRequest("Paid", 10));
        (await noop.Content.ReadFromJsonAsync<ProposalResponse>())!.Status.Should().Be("Approved");
        using var updated = await economicOperator.PutAsJsonAsync($"{path}/price", change);

        updated.StatusCode.Should().Be(HttpStatusCode.OK);
        var saved = await economicOperator.GetFromJsonAsync<ProposalResponse>(path);
        saved!.Status.Should().Be("PendingApproval");
        saved.Experience.Should().BeEquivalentTo(created.Experience with { PriceEur = 12.50m });
        var detail = await tourist.GetFromJsonAsync<PublishedItineraryDetailResponse>($"/api/itineraries/{itinerary.Id}");
        detail!.Experiences.Should().BeEmpty();
    }

    private HttpClient Operator(string? id = "operator", string? role = "Operator")
    {
        var client = fixture.CreateClientWithHeaders(null, role);
        if (id is not null)
        {
            client.DefaultRequestHeaders.Add(HttpContextCurrentUser.OperatorIdHeader, id);
        }

        return client;
    }

    private async Task<int> CountAsync()
    {
        using var scope = fixture.Services.CreateScope();
        return await scope.ServiceProvider.GetRequiredService<AppDbContext>().Set<ExperienceProposal>().CountAsync();
    }

    private async Task SeedStatusAsync(Guid id, ProposalStatus status)
    {
        using var scope = fixture.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        await db.Database.ExecuteSqlInterpolatedAsync(
            $"UPDATE experience_proposals SET status = {status.ToString()} WHERE id = {id}");
    }

    private static async Task<ItineraryResponse> PublishedAsync(HttpClient editor, bool open)
    {
        using var draft = await editor.PostAsJsonAsync("/api/editor/itineraries",
            new CreateItineraryRequest("Abbeys", "Heritage", "Walking route", "Marche"));
        draft.StatusCode.Should().Be(HttpStatusCode.Created);
        var id = (await draft.Content.ReadFromJsonAsync<ItineraryResponse>())!.Id;
        foreach (var name in new[] { "Abbey", "Museum", "Square" })
        {
            using var stop = await editor.PostAsJsonAsync($"/api/editor/itineraries/{id}/stops",
                new FixedStopRequest(name, "Entrance", 43, 13));
            stop.StatusCode.Should().Be(HttpStatusCode.Created);
        }

        using var publish = await editor.PostAsync($"/api/editor/itineraries/{id}/publish", null);
        publish.StatusCode.Should().Be(HttpStatusCode.OK);
        if (open)
        {
            await ParticipationAsync(editor, id, "Open");
        }

        return (await publish.Content.ReadFromJsonAsync<ItineraryResponse>())!;
    }

    private static async Task ParticipationAsync(HttpClient editor, Guid id, string status)
    {
        using var response = await editor.PutAsJsonAsync($"/api/editor/itineraries/{id}/participation",
            new SetParticipationStatusRequest(status));
        response.StatusCode.Should().Be(HttpStatusCode.OK);
    }

    private static SubmitProposalRequest Request(ItineraryResponse itinerary) => new(
        itinerary.Stops[0].Id, itinerary.Stops[1].Id, "Guided tour", "See the abbey",
        "Main entrance", 43, 13, "Free", null);

    private static string SubmitPath(Guid itineraryId) => $"/api/operator/itineraries/{itineraryId}/proposals";

    private static async Task<ProposalResponse> SubmitAsync(HttpClient client, Guid id, SubmitProposalRequest request)
    {
        using var response = await client.PostAsJsonAsync(SubmitPath(id), request);
        response.StatusCode.Should().Be(HttpStatusCode.Created);
        var body = (await response.Content.ReadFromJsonAsync<ProposalResponse>())!;
        response.Headers.Location!.ToString().Should().Be($"/api/operator/proposals/{body.Experience.Id}");
        return body;
    }

    private static async Task<JsonElement> AssertProblemAsync(
        HttpResponseMessage response, HttpStatusCode expected, params string[] codes)
    {
        response.StatusCode.Should().Be(expected);
        response.Content.Headers.ContentType!.MediaType.Should().Be("application/problem+json");
        var problem = await response.Content.ReadFromJsonAsync<JsonElement>();
        problem.GetProperty("errors").EnumerateArray().Select(error => error.GetProperty("code").GetString())
            .Should().Contain(codes);
        return problem;
    }
}
