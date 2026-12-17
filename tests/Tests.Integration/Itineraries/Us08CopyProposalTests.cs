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
[Trait("Story", "US08")]
public sealed class Us08CopyProposalTests(PostgresApiFixture fixture) : IAsyncLifetime
{
    public Task InitializeAsync() => fixture.ResetDatabaseAsync();
    public Task DisposeAsync() => Task.CompletedTask;

    [Theory]
    [InlineData(ProposalStatus.PendingApproval)]
    [InlineData(ProposalStatus.Approved)]
    [InlineData(ProposalStatus.Rejected)]
    [InlineData(ProposalStatus.Withdrawn)]
    [Trait("AC", "AC01")]
    public async Task US08_AC01_PostCopy_FromAnyStatusToDifferentOpenItinerary_Returns201AndPersists(
        ProposalStatus sourceStatus)
    {
        using var editor = fixture.CreateClientWithHeaders("editor-1", "Editor");
        using var economicOperator = Operator("operator-1");
        var sourceItinerary = await PublishedAsync(editor, open: true, title: "Source Trail");
        var targetItinerary = await PublishedAsync(editor, open: true, title: "Target Trail");
        var source = await SubmitPaidProposalAsync(economicOperator, sourceItinerary);
        await SeedStatusAsync(source.Experience.Id, sourceStatus);

        using var response = await economicOperator.PostAsJsonAsync(
            CopyPath(source.Experience.Id),
            new CopyProposalRequest(targetItinerary.Id, targetItinerary.Stops[1].Id, targetItinerary.Stops[2].Id));

        response.StatusCode.Should().Be(HttpStatusCode.Created);
        var copy = (await response.Content.ReadFromJsonAsync<ProposalResponse>())!;
        response.Headers.Location!.ToString().Should().Be($"/api/operator/proposals/{copy.Experience.Id}");
        copy.ItineraryId.Should().Be(targetItinerary.Id);
        copy.Status.Should().Be(nameof(ProposalStatus.PendingApproval));
        copy.Experience.FromStopId.Should().Be(targetItinerary.Stops[1].Id);
        copy.Experience.ToStopId.Should().Be(targetItinerary.Stops[2].Id);

        var persistedCopy = await economicOperator.GetFromJsonAsync<ProposalResponse>(response.Headers.Location);
        persistedCopy.Should().NotBeNull();
        persistedCopy!.ItineraryId.Should().Be(targetItinerary.Id);
        persistedCopy.Status.Should().Be(nameof(ProposalStatus.PendingApproval));
    }

    [Fact]
    [Trait("AC", "AC01")]
    public async Task US08_AC01_PostCopy_ToDifferentSegmentOfSameOpenItineraryWithoutTargetId_Returns201()
    {
        using var editor = fixture.CreateClientWithHeaders("editor-1", "Editor");
        using var economicOperator = Operator("operator-1");
        var itinerary = await PublishedAsync(editor, open: true);
        var source = await SubmitPaidProposalAsync(economicOperator, itinerary);

        using var response = await economicOperator.PostAsJsonAsync(
            CopyPath(source.Experience.Id),
            new CopyProposalRequest(null, itinerary.Stops[1].Id, itinerary.Stops[2].Id));

        response.StatusCode.Should().Be(HttpStatusCode.Created);
        var copy = (await response.Content.ReadFromJsonAsync<ProposalResponse>())!;
        copy.ItineraryId.Should().Be(itinerary.Id);
        copy.Experience.FromStopId.Should().Be(itinerary.Stops[1].Id);
        copy.Experience.ToStopId.Should().Be(itinerary.Stops[2].Id);
        copy.SourceProposalId.Should().Be(source.Experience.Id);
    }

    [Fact]
    [Trait("AC", "AC02")]
    public async Task US08_AC02_GetPrefillThenPostCopy_InheritsAllDataAndSupportsValidOverridesAndClearing()
    {
        using var editor = fixture.CreateClientWithHeaders("editor-1", "Editor");
        using var economicOperator = Operator("operator-1");
        var sourceItinerary = await PublishedAsync(editor, open: true, title: "Source");
        var targetItinerary = await PublishedAsync(editor, open: true, title: "Target");
        var source = await SubmitPaidProposalAsync(economicOperator, sourceItinerary);

        var prefill = (await economicOperator.GetFromJsonAsync<ProposalResponse>($"/api/operator/proposals/{source.Experience.Id}"))!;
        prefill.Experience.Should().BeEquivalentTo(source.Experience);

        using var inheritedResponse = await economicOperator.PostAsJsonAsync(
            CopyPath(source.Experience.Id),
            new CopyProposalRequest(targetItinerary.Id, targetItinerary.Stops[0].Id, targetItinerary.Stops[1].Id));
        inheritedResponse.StatusCode.Should().Be(HttpStatusCode.Created);

        var inherited = (await inheritedResponse.Content.ReadFromJsonAsync<ProposalResponse>())!;
        var inheritedPersisted = (await economicOperator.GetFromJsonAsync<ProposalResponse>(inheritedResponse.Headers.Location))!;
        inheritedPersisted.Experience.Title.Should().Be(prefill.Experience.Title);
        inheritedPersisted.Experience.Description.Should().Be(prefill.Experience.Description);
        inheritedPersisted.Experience.LocationLabel.Should().Be(prefill.Experience.LocationLabel);
        inheritedPersisted.Experience.Latitude.Should().Be(prefill.Experience.Latitude);
        inheritedPersisted.Experience.Longitude.Should().Be(prefill.Experience.Longitude);
        inheritedPersisted.Experience.Pricing.Should().Be(prefill.Experience.Pricing);
        inheritedPersisted.Experience.PriceEur.Should().Be(prefill.Experience.PriceEur);
        inheritedPersisted.Experience.DurationMinutes.Should().Be(prefill.Experience.DurationMinutes);
        inheritedPersisted.Experience.Schedule.Should().Equal(prefill.Experience.Schedule);

        using var overriddenResponse = await economicOperator.PostAsJsonAsync(
            CopyPath(source.Experience.Id),
            new CopyProposalRequest(
                targetItinerary.Id,
                targetItinerary.Stops[1].Id,
                targetItinerary.Stops[2].Id,
                Title: "Free Sunset Tasting",
                Description: "Adapted tasting experience",
                Latitude: 43.9,
                Longitude: 12.8,
                Pricing: "Free",
                Schedule: [],
                ClearLocationLabel: true,
                ClearDurationMinutes: true));
        overriddenResponse.StatusCode.Should().Be(HttpStatusCode.Created);

        var overridden = (await economicOperator.GetFromJsonAsync<ProposalResponse>(overriddenResponse.Headers.Location))!;
        overridden.Experience.Title.Should().Be("Free Sunset Tasting");
        overridden.Experience.Description.Should().Be("Adapted tasting experience");
        overridden.Experience.LocationLabel.Should().BeNull();
        overridden.Experience.Latitude.Should().Be(43.9);
        overridden.Experience.Longitude.Should().Be(12.8);
        overridden.Experience.Pricing.Should().Be("Free");
        overridden.Experience.PriceEur.Should().Be(0m);
        overridden.Experience.DurationMinutes.Should().BeNull();
        overridden.Experience.Schedule.Should().BeEmpty();
        inherited.Experience.Id.Should().NotBe(overridden.Experience.Id);
    }

    [Fact]
    [Trait("AC", "AC02")]
    public async Task US08_AC02_PostCopy_WithInvalidUS07Overrides_Returns400AndPersistsNothing()
    {
        using var editor = fixture.CreateClientWithHeaders("editor-1", "Editor");
        using var economicOperator = Operator("operator-1");
        var sourceItinerary = await PublishedAsync(editor, open: true);
        var targetItinerary = await PublishedAsync(editor, open: true);
        var source = await SubmitPaidProposalAsync(economicOperator, sourceItinerary);

        using var invalidFields = await economicOperator.PostAsJsonAsync(
            CopyPath(source.Experience.Id),
            new CopyProposalRequest(
                targetItinerary.Id,
                targetItinerary.Stops[0].Id,
                targetItinerary.Stops[1].Id,
                Title: "   ",
                Description: "",
                Latitude: 95,
                Pricing: "Paid",
                PriceEur: -10,
                DurationMinutes: 0));
        await AssertProblemAsync(invalidFields, HttpStatusCode.BadRequest,
            "proposal.title.required", "proposal.description.required",
            "proposal.latitude.out_of_range", "proposal.priceEur.invalid", "proposal.durationMinutes.invalid");

        using var freeWithNonZeroPrice = await economicOperator.PostAsJsonAsync(
            CopyPath(source.Experience.Id),
            new CopyProposalRequest(
                targetItinerary.Id,
                targetItinerary.Stops[0].Id,
                targetItinerary.Stops[1].Id,
                Pricing: "Free",
                PriceEur: 5));
        await AssertProblemAsync(freeWithNonZeroPrice, HttpStatusCode.BadRequest, "proposal.priceEur.invalid");

        using var overlappingSchedule = await economicOperator.PostAsJsonAsync(
            CopyPath(source.Experience.Id),
            new CopyProposalRequest(
                targetItinerary.Id,
                targetItinerary.Stops[0].Id,
                targetItinerary.Stops[1].Id,
                Schedule:
                [
                    new("Monday", new TimeOnly(9, 0), new TimeOnly(11, 0)),
                    new("Monday", new TimeOnly(10, 0), new TimeOnly(12, 0))
                ]));
        await AssertProblemAsync(overlappingSchedule, HttpStatusCode.BadRequest, "proposal.schedule.invalid");

        var invalidJsonPayload = JsonSerializer.Serialize(new
        {
            targetItineraryId = targetItinerary.Id,
            fromStopId = targetItinerary.Stops[0].Id,
            toStopId = targetItinerary.Stops[1].Id,
            pricing = "Paid",
            priceEur = "not-a-number"
        });
        using var invalidJson = await economicOperator.PostAsync(
            CopyPath(source.Experience.Id),
            new StringContent(invalidJsonPayload, Encoding.UTF8, "application/json"));
        await AssertProblemAsync(invalidJson, HttpStatusCode.BadRequest, "request.invalid_json");

        (await CountProposalsAsync()).Should().Be(1);
    }

    [Fact]
    [Trait("AC", "AC03")]
    public async Task US08_AC03_PostCopy_SavesPendingCopyAndLeavesOriginalUnchanged()
    {
        using var editor = fixture.CreateClientWithHeaders("editor-1", "Editor");
        using var economicOperator = Operator("operator-1");
        var sourceItinerary = await PublishedAsync(editor, open: true);
        var targetItinerary = await PublishedAsync(editor, open: true);
        var source = await SubmitPaidProposalAsync(economicOperator, sourceItinerary);
        await SeedStatusAsync(source.Experience.Id, ProposalStatus.Approved);

        using var response = await economicOperator.PostAsJsonAsync(
            CopyPath(source.Experience.Id),
            new CopyProposalRequest(
                targetItinerary.Id,
                targetItinerary.Stops[0].Id,
                targetItinerary.Stops[1].Id,
                Title: "Copied Experience",
                PriceEur: 35m));

        response.StatusCode.Should().Be(HttpStatusCode.Created);
        var copy = (await response.Content.ReadFromJsonAsync<ProposalResponse>())!;
        copy.Status.Should().Be(nameof(ProposalStatus.PendingApproval));
        copy.OperatorId.Should().Be("operator-1");
        copy.Experience.Id.Should().NotBe(source.Experience.Id);
        copy.Experience.Title.Should().Be("Copied Experience");
        copy.Experience.PriceEur.Should().Be(35m);

        var reloadedOriginal = (await economicOperator.GetFromJsonAsync<ProposalResponse>(
            $"/api/operator/proposals/{source.Experience.Id}"))!;
        reloadedOriginal.Status.Should().Be(nameof(ProposalStatus.Approved));
        reloadedOriginal.Experience.Title.Should().Be(source.Experience.Title);
        reloadedOriginal.Experience.PriceEur.Should().Be(source.Experience.PriceEur);
        reloadedOriginal.SourceProposalId.Should().BeNull();
        reloadedOriginal.CopiedAtUtc.Should().BeNull();
        (await CountProposalsAsync()).Should().Be(2);
    }

    [Fact]
    [Trait("AC", "AC04")]
    public async Task US08_AC04_PostCopy_ToSameSegment_Returns409WithExplanatoryMessageAndCreatesNothing()
    {
        using var editor = fixture.CreateClientWithHeaders("editor-1", "Editor");
        using var economicOperator = Operator("operator-1");
        var itinerary = await PublishedAsync(editor, open: true);
        var source = await SubmitPaidProposalAsync(economicOperator, itinerary);

        using var response = await economicOperator.PostAsJsonAsync(
            CopyPath(source.Experience.Id),
            new CopyProposalRequest(itinerary.Id, source.Experience.FromStopId, source.Experience.ToStopId));

        var problem = await AssertProblemAsync(response, HttpStatusCode.Conflict, "proposal.copy.same_segment");
        problem.GetProperty("detail").GetString().Should().Contain("same segment");
        (await CountProposalsAsync()).Should().Be(1);
    }

    [Theory]
    [InlineData(null, "Operator", HttpStatusCode.Unauthorized, "auth.unauthorized")]
    [InlineData("operator-1", null, HttpStatusCode.Unauthorized, "auth.unauthorized")]
    [InlineData("operator-1", "Editor", HttpStatusCode.Forbidden, "auth.forbidden")]
    [InlineData("other-operator", "Operator", HttpStatusCode.Forbidden, "proposal.forbidden")]
    [Trait("AC", "AC05")]
    public async Task US08_AC05_PostCopy_InvalidAuthOrNonOwner_Returns401Or403AndCreatesNothing(
        string? operatorId, string? role, HttpStatusCode expectedStatus, string expectedCode)
    {
        using var editor = fixture.CreateClientWithHeaders("editor-1", "Editor");
        using var owner = Operator("operator-1");
        using var caller = Operator(operatorId, role);
        var sourceItinerary = await PublishedAsync(editor, open: true);
        var targetItinerary = await PublishedAsync(editor, open: true);
        var source = await SubmitPaidProposalAsync(owner, sourceItinerary);

        using var response = await caller.PostAsJsonAsync(
            CopyPath(source.Experience.Id),
            new CopyProposalRequest(targetItinerary.Id, targetItinerary.Stops[0].Id, targetItinerary.Stops[1].Id));

        var problem = await AssertProblemAsync(response, expectedStatus, expectedCode);
        problem.GetProperty("detail").GetString().Should().NotBeNullOrWhiteSpace();
        (await CountProposalsAsync()).Should().Be(1);
    }

    [Fact]
    [Trait("AC", "AC05")]
    public async Task US08_AC05_PostCopy_UnknownSourceOrTargetOrInvalidSegment_Returns404Or400AndCreatesNothing()
    {
        using var editor = fixture.CreateClientWithHeaders("editor-1", "Editor");
        using var economicOperator = Operator("operator-1");
        var sourceItinerary = await PublishedAsync(editor, open: true);
        var targetItinerary = await PublishedAsync(editor, open: true);
        var source = await SubmitPaidProposalAsync(economicOperator, sourceItinerary);

        using var unknownSource = await economicOperator.PostAsJsonAsync(
            CopyPath(Guid.NewGuid()),
            new CopyProposalRequest(targetItinerary.Id, targetItinerary.Stops[0].Id, targetItinerary.Stops[1].Id));
        await AssertProblemAsync(unknownSource, HttpStatusCode.NotFound, "proposal.not_found");

        using var unknownTargetItinerary = await economicOperator.PostAsJsonAsync(
            CopyPath(source.Experience.Id),
            new CopyProposalRequest(Guid.NewGuid(), targetItinerary.Stops[0].Id, targetItinerary.Stops[1].Id));
        await AssertProblemAsync(unknownTargetItinerary, HttpStatusCode.NotFound, "itinerary.not_found");

        CopyProposalRequest[] invalidSegments =
        [
            new(targetItinerary.Id, Guid.NewGuid(), targetItinerary.Stops[1].Id),
            new(targetItinerary.Id, targetItinerary.Stops[0].Id, targetItinerary.Stops[2].Id),
            new(targetItinerary.Id, targetItinerary.Stops[1].Id, targetItinerary.Stops[0].Id),
            new(targetItinerary.Id, targetItinerary.Stops[0].Id, sourceItinerary.Stops[1].Id)
        ];
        foreach (var invalidRequest in invalidSegments)
        {
            using var response = await economicOperator.PostAsJsonAsync(CopyPath(source.Experience.Id), invalidRequest);
            var problem = await AssertProblemAsync(response, HttpStatusCode.BadRequest, "proposal.segment.invalid");
            problem.GetProperty("detail").GetString().Should().NotBeNullOrWhiteSpace();
        }

        (await CountProposalsAsync()).Should().Be(1);
    }

    [Fact]
    [Trait("AC", "AC05")]
    public async Task US08_AC05_PostCopy_ToClosedOrDraftItineraryOrConcurrentClose_Returns409AndCreatesNothing()
    {
        using var editor = fixture.CreateClientWithHeaders("editor-1", "Editor");
        using var economicOperator = Operator("operator-1");
        var openItinerary = await PublishedAsync(editor, open: true);
        var closedItinerary = await PublishedAsync(editor, open: false);
        var draftItinerary = await DraftWithStopsAsync(editor);
        var source = await SubmitPaidProposalAsync(economicOperator, openItinerary);

        using var closedResponse = await economicOperator.PostAsJsonAsync(
            CopyPath(source.Experience.Id),
            new CopyProposalRequest(closedItinerary.Id, closedItinerary.Stops[0].Id, closedItinerary.Stops[1].Id));
        var closedProblem = await AssertProblemAsync(closedResponse, HttpStatusCode.Conflict, "itinerary.participation_closed");
        closedProblem.GetProperty("detail").GetString().Should().Contain("Participation is closed");

        using var draftResponse = await economicOperator.PostAsJsonAsync(
            CopyPath(source.Experience.Id),
            new CopyProposalRequest(draftItinerary.Id, draftItinerary.Stops[0].Id, draftItinerary.Stops[1].Id));
        await AssertProblemAsync(draftResponse, HttpStatusCode.Conflict, "itinerary.participation_closed");

        // Verify atomic transaction re-check if participation closes concurrently between read and save.
        var targetItinerary = await PublishedAsync(editor, open: true);
        using var scope = fixture.Services.CreateScope();
        var itineraryStore = scope.ServiceProvider.GetRequiredService<IItineraryStore>();
        var proposalStore = scope.ServiceProvider.GetRequiredService<IProposalStore>();
        var openSnapshot = (await itineraryStore.FindByIdAsync(targetItinerary.Id, default))!;
        var sourceEntity = (await proposalStore.FindAsync(source.Experience.Id, default))!;
        var copyEntity = sourceEntity.CopyTo(
            openSnapshot,
            targetItinerary.Stops[0].Id,
            targetItinerary.Stops[1].Id,
            "operator-1",
            new ExperienceDetails("Copy", "Desc", null, 43, 13, ExperiencePricing.Free, null, null, []),
            DateTimeOffset.UtcNow).Value;
        await ParticipationAsync(editor, targetItinerary.Id, "Closed");

        var concurrentResult = await proposalStore.AddWhileParticipationOpenAsync(copyEntity, default);
        concurrentResult.Errors.Should().ContainSingle().Which.Code.Should().Be("itinerary.participation_closed");
        (await CountProposalsAsync()).Should().Be(1);
    }

    [Fact]
    [Trait("AC", "AC06")]
    public async Task US08_AC06_CopyMetadataAndIndependence_PreservesLinkAndIsolatesPriceAndWithdrawal()
    {
        using var editor = fixture.CreateClientWithHeaders("editor-1", "Editor");
        using var economicOperator = Operator("operator-1");
        using var tourist = fixture.CreateClient();
        var sourceItinerary = await PublishedAsync(editor, open: true);
        var targetItinerary = await PublishedAsync(editor, open: true);
        var source = await SubmitPaidProposalAsync(economicOperator, sourceItinerary);
        await SeedStatusAsync(source.Experience.Id, ProposalStatus.Approved);

        var beforeCopy = DateTimeOffset.UtcNow.AddSeconds(-1);
        using var copyResponse = await economicOperator.PostAsJsonAsync(
            CopyPath(source.Experience.Id),
            new CopyProposalRequest(targetItinerary.Id, targetItinerary.Stops[0].Id, targetItinerary.Stops[1].Id));
        copyResponse.StatusCode.Should().Be(HttpStatusCode.Created);
        var afterCopy = DateTimeOffset.UtcNow.AddSeconds(1);

        var copy = (await copyResponse.Content.ReadFromJsonAsync<ProposalResponse>())!;
        copy.SourceProposalId.Should().Be(source.Experience.Id);
        copy.CopiedAtUtc.Should().NotBeNull();
        copy.CopiedAtUtc!.Value.Should().BeOnOrAfter(beforeCopy).And.BeOnOrBefore(afterCopy);

        // Unapproved copy does not appear on tourist detail, and approved original keeps public contract clean.
        var targetDetail = (await tourist.GetFromJsonAsync<PublishedItineraryDetailResponse>($"/api/itineraries/{targetItinerary.Id}"))!;
        targetDetail.Experiences.Should().BeEmpty();

        // Changing copy price does not alter original price or status.
        using var copyPriceUpdate = await economicOperator.PutAsJsonAsync(
            $"/api/operator/proposals/{copy.Experience.Id}/price",
            new ChangeProposalPriceRequest("Paid", 42m));
        copyPriceUpdate.StatusCode.Should().Be(HttpStatusCode.OK);
        var sourceAfterCopyEdit = (await economicOperator.GetFromJsonAsync<ProposalResponse>(
            $"/api/operator/proposals/{source.Experience.Id}"))!;
        sourceAfterCopyEdit.Status.Should().Be(nameof(ProposalStatus.Approved));
        sourceAfterCopyEdit.Experience.PriceEur.Should().Be(25m);

        // Changing original price does not alter copy price, title, or copy metadata.
        using var sourcePriceUpdate = await economicOperator.PutAsJsonAsync(
            $"/api/operator/proposals/{source.Experience.Id}/price",
            new ChangeProposalPriceRequest("Free", 0m));
        sourcePriceUpdate.StatusCode.Should().Be(HttpStatusCode.OK);
        var copyAfterSourceEdit = (await economicOperator.GetFromJsonAsync<ProposalResponse>(
            $"/api/operator/proposals/{copy.Experience.Id}"))!;
        copyAfterSourceEdit.Experience.Pricing.Should().Be("Paid");
        copyAfterSourceEdit.Experience.PriceEur.Should().Be(42m);
        copyAfterSourceEdit.SourceProposalId.Should().Be(source.Experience.Id);
        copyAfterSourceEdit.CopiedAtUtc.Should().NotBeNull();
        copyAfterSourceEdit.CopiedAtUtc!.Value.Should().BeCloseTo(copy.CopiedAtUtc!.Value, TimeSpan.FromMicroseconds(1));

        // Withdrawing original (US16 state) leaves copy intact; withdrawing copy leaves original intact.
        await SeedStatusAsync(source.Experience.Id, ProposalStatus.Withdrawn);
        var copyAfterSourceWithdraw = (await economicOperator.GetFromJsonAsync<ProposalResponse>(
            $"/api/operator/proposals/{copy.Experience.Id}"))!;
        copyAfterSourceWithdraw.Status.Should().Be(nameof(ProposalStatus.PendingApproval));
        copyAfterSourceWithdraw.SourceProposalId.Should().Be(source.Experience.Id);
        copyAfterSourceWithdraw.CopiedAtUtc.Should().NotBeNull();
        copyAfterSourceWithdraw.CopiedAtUtc!.Value.Should().BeCloseTo(copy.CopiedAtUtc!.Value, TimeSpan.FromMicroseconds(1));

        await SeedStatusAsync(copy.Experience.Id, ProposalStatus.Withdrawn);
        var sourceAfterCopyWithdraw = (await economicOperator.GetFromJsonAsync<ProposalResponse>(
            $"/api/operator/proposals/{source.Experience.Id}"))!;
        sourceAfterCopyWithdraw.Status.Should().Be(nameof(ProposalStatus.Withdrawn));
        sourceAfterCopyWithdraw.Experience.PriceEur.Should().Be(0m);
    }

    private HttpClient Operator(string? id, string? role = "Operator")
    {
        var client = fixture.CreateClientWithHeaders(null, role);
        if (id is not null)
        {
            client.DefaultRequestHeaders.Add(HttpContextCurrentUser.OperatorIdHeader, id);
        }

        return client;
    }

    private async Task<int> CountProposalsAsync()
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

    private static async Task<ItineraryResponse> DraftWithStopsAsync(HttpClient editor, string title = "Abbeys")
    {
        using var draft = await editor.PostAsJsonAsync("/api/editor/itineraries",
            new CreateItineraryRequest(title, "Heritage", "Walking route", "Marche"));
        draft.StatusCode.Should().Be(HttpStatusCode.Created);
        var id = (await draft.Content.ReadFromJsonAsync<ItineraryResponse>())!.Id;
        foreach (var name in new[] { "Abbey", "Museum", "Square" })
        {
            using var stop = await editor.PostAsJsonAsync($"/api/editor/itineraries/{id}/stops",
                new FixedStopRequest(name, "Entrance", 43, 13));
            stop.StatusCode.Should().Be(HttpStatusCode.Created);
        }

        return (await editor.GetFromJsonAsync<ItineraryResponse>($"/api/editor/itineraries/{id}"))!;
    }

    private static async Task<ItineraryResponse> PublishedAsync(HttpClient editor, bool open, string title = "Abbeys")
    {
        var draft = await DraftWithStopsAsync(editor, title);
        using var publish = await editor.PostAsync($"/api/editor/itineraries/{draft.Id}/publish", null);
        publish.StatusCode.Should().Be(HttpStatusCode.OK);
        if (open)
        {
            await ParticipationAsync(editor, draft.Id, "Open");
        }

        return (await publish.Content.ReadFromJsonAsync<ItineraryResponse>())!;
    }

    private static async Task ParticipationAsync(HttpClient editor, Guid id, string status)
    {
        using var response = await editor.PutAsJsonAsync($"/api/editor/itineraries/{id}/participation",
            new SetParticipationStatusRequest(status));
        response.StatusCode.Should().Be(HttpStatusCode.OK);
    }

    private static async Task<ProposalResponse> SubmitPaidProposalAsync(HttpClient client, ItineraryResponse itinerary)
    {
        var request = new SubmitProposalRequest(
            itinerary.Stops[0].Id,
            itinerary.Stops[1].Id,
            "Abbey Tasting",
            "Guided wine and local food tasting.",
            "Cloister garden",
            43.6011,
            13.3144,
            "Paid",
            25m,
            90,
            [
                new("Monday", new TimeOnly(9, 0), new TimeOnly(11, 0)),
                new("Wednesday", new TimeOnly(14, 0), new TimeOnly(16, 30))
            ]);
        using var response = await client.PostAsJsonAsync($"/api/operator/itineraries/{itinerary.Id}/proposals", request);
        response.StatusCode.Should().Be(HttpStatusCode.Created);
        return (await response.Content.ReadFromJsonAsync<ProposalResponse>())!;
    }

    private static string CopyPath(Guid proposalId) => $"/api/operator/proposals/{proposalId}/copy";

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
