using System.Net;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using TouristItineraries.Application.Itineraries;
using TouristItineraries.Domain.Common;
using TouristItineraries.Infrastructure.Persistence;
using TouristItineraries.Tests.Integration.Fixtures;
using Xunit;

namespace TouristItineraries.Tests.Integration.Itineraries;

[Collection("Postgres")]
[Trait("Story", "US03")]
public sealed class Us03ReorderFixedStopsTests(PostgresApiFixture fixture) : IAsyncLifetime
{
    public Task InitializeAsync() => fixture.ResetDatabaseAsync();

    public Task DisposeAsync() => Task.CompletedTask;

    [Fact]
    [Trait("AC", "AC01")]
    public async Task US03_AC01_PutStopsOrder_ValidSequence_UpdatesPositionsAndPersists()
    {
        using var owner = fixture.CreateClientWithHeaders("owner", "Editor");
        var path = await CreateDraftAsync(owner);
        var (first, second, third) = await AddThreeStopsAsync(owner, path);

        using var response = await owner.PutAsJsonAsync(
            $"{path}/stops/order",
            new ReorderStopsRequest([third.Id, first.Id, second.Id]));

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var updated = (await response.Content.ReadFromJsonAsync<ItineraryResponse>())!;
        updated.Stops.Select(stop => (stop.Id, stop.Position)).Should().Equal(
            (third.Id, 1),
            (first.Id, 2),
            (second.Id, 3));
    }

    [Fact]
    [Trait("AC", "AC01")]
    public async Task US03_AC01_PutStopsOrder_SingleStop_SucceedsWithPositionOneAndNoSegments()
    {
        using var owner = fixture.CreateClientWithHeaders("owner", "Editor");
        var path = await CreateDraftAsync(owner);
        var only = await AddStopAsync(owner, path, new("Abbey", "Main entrance", 43.6, 13.3));

        using var response = await owner.PutAsJsonAsync(
            $"{path}/stops/order",
            new ReorderStopsRequest([only.Id]));

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var updated = (await response.Content.ReadFromJsonAsync<ItineraryResponse>())!;
        updated.Stops.Should().ContainSingle().Which.Should().Be(only with { Position = 1 });
        updated.Segments.Should().BeEmpty();
    }

    [Fact]
    [Trait("AC", "AC01")]
    public async Task US03_AC01_PutStopsOrder_EmptyItinerary_Returns400ProblemDetails()
    {
        using var owner = fixture.CreateClientWithHeaders("owner", "Editor");
        var path = await CreateDraftAsync(owner);

        using var response = await owner.PutAsJsonAsync(
            $"{path}/stops/order",
            new ReorderStopsRequest([]));

        await AssertProblemAsync(response, HttpStatusCode.BadRequest, "stops.order.empty");
    }

    [Theory]
    [InlineData(null, "Editor", HttpStatusCode.Unauthorized, "auth.unauthorized")]
    [InlineData("owner", null, HttpStatusCode.Unauthorized, "auth.unauthorized")]
    [InlineData("owner", "Tourist", HttpStatusCode.Forbidden, "auth.forbidden")]
    [InlineData("unknown-editor", "Editor", HttpStatusCode.Forbidden, "itinerary.forbidden")]
    [InlineData("other-editor", "Editor", HttpStatusCode.Forbidden, "itinerary.forbidden")]
    [Trait("AC", "AC01")]
    public async Task US03_AC01_PutStopsOrder_UnauthorizedOrNonOwner_Returns401Or403WithoutChangingOrder(
        string? editor,
        string? role,
        HttpStatusCode expectedStatus,
        string expectedCode)
    {
        using var owner = fixture.CreateClientWithHeaders("owner", "Editor");
        using var caller = fixture.CreateClientWithHeaders(editor, role);
        var path = await CreateDraftAsync(owner);
        var (first, second, third) = await AddThreeStopsAsync(owner, path);
        if (editor == "other-editor")
        {
            await CreateDraftAsync(caller);
        }

        using var response = await caller.PutAsJsonAsync(
            $"{path}/stops/order",
            new ReorderStopsRequest([third.Id, second.Id, first.Id]));

        await AssertProblemAsync(response, expectedStatus, expectedCode);
        (await ReadDraftAsync(owner, path)).Stops.Select(stop => stop.Id)
            .Should().Equal(first.Id, second.Id, third.Id);
    }

    [Fact]
    [Trait("AC", "AC01")]
    public async Task US03_AC01_PutStopsOrder_UnknownItinerary_Returns404()
    {
        using var owner = fixture.CreateClientWithHeaders("owner", "Editor");

        using var response = await owner.PutAsJsonAsync(
            $"/api/editor/itineraries/{Guid.NewGuid()}/stops/order",
            new ReorderStopsRequest([Guid.NewGuid()]));

        await AssertProblemAsync(response, HttpStatusCode.NotFound, "itinerary.not_found");
    }

    [Fact]
    [Trait("AC", "AC01")]
    public async Task US03_AC01_PutStopsOrder_PublishedItinerary_Returns409WithoutChangingOrder()
    {
        using var owner = fixture.CreateClientWithHeaders("owner", "Editor");
        var path = await CreateDraftAsync(owner);
        var (first, second, third) = await AddThreeStopsAsync(owner, path);
        var draft = await ReadDraftAsync(owner, path);
        using (var scope = fixture.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            await db.Database.ExecuteSqlInterpolatedAsync(
                $"UPDATE itineraries SET status = 'Published' WHERE id = {draft.Id}");
        }

        using var response = await owner.PutAsJsonAsync(
            $"{path}/stops/order",
            new ReorderStopsRequest([third.Id, first.Id, second.Id]));

        await AssertProblemAsync(response, HttpStatusCode.Conflict, "itinerary.not_draft");
        (await ReadDraftAsync(owner, path)).Stops.Select(stop => stop.Id)
            .Should().Equal(first.Id, second.Id, third.Id);
    }

    [Fact]
    [Trait("AC", "AC01")]
    public async Task US03_AC01_PutStopsOrder_ConcurrentModification_Returns409AndAllowsRetry()
    {
        using var owner = fixture.CreateClientWithHeaders("owner", "Editor");
        var path = await CreateDraftAsync(owner);
        var firstStop = await AddStopAsync(owner, path, new("Abbey", "Entrance", 43.6, 13.3));
        var secondStop = await AddStopAsync(owner, path, new("Square", "Fountain", 43.5, 13.2));
        var draft = await ReadDraftAsync(owner, path);

        using var firstScope = fixture.Services.CreateScope();
        using var staleScope = fixture.Services.CreateScope();
        var firstStore = firstScope.ServiceProvider.GetRequiredService<IItineraryStore>();
        var staleStore = staleScope.ServiceProvider.GetRequiredService<IItineraryStore>();
        var first = (await firstStore.FindForUpdateAsync(draft.Id, default))!;
        var stale = (await staleStore.FindForUpdateAsync(draft.Id, default))!;

        first.ReorderStops([secondStop.Id, firstStop.Id], draft.UpdatedAtUtc.AddSeconds(1)).IsSuccess.Should().BeTrue();
        stale.ReorderStops([secondStop.Id, firstStop.Id], draft.UpdatedAtUtc.AddSeconds(1)).IsSuccess.Should().BeTrue();
        (await firstStore.SaveStopChangesAsync(first, default)).IsSuccess.Should().BeTrue();
        var collision = await staleStore.SaveStopChangesAsync(stale, default);

        collision.Errors.Should().ContainSingle(error =>
            error.Type == ErrorType.Conflict && error.Code == "itinerary.concurrent_change");
        (await ReadDraftAsync(owner, path)).Stops.Select(stop => stop.Id)
            .Should().Equal(secondStop.Id, firstStop.Id);

        using var retry = await owner.PutAsJsonAsync(
            $"{path}/stops/order",
            new ReorderStopsRequest([firstStop.Id, secondStop.Id]));
        retry.StatusCode.Should().Be(HttpStatusCode.OK);
        (await ReadDraftAsync(owner, path)).Stops.Select(stop => stop.Id)
            .Should().Equal(firstStop.Id, secondStop.Id);
    }

    [Fact]
    [Trait("AC", "AC02")]
    public async Task US03_AC02_ReopenDraftAfterMultipleReorders_DisplaysStopsInChosenOrder()
    {
        using var owner = fixture.CreateClientWithHeaders("owner", "Editor");
        var path = await CreateDraftAsync(owner);
        var (first, second, third) = await AddThreeStopsAsync(owner, path);

        using var firstPut = await owner.PutAsJsonAsync(
            $"{path}/stops/order",
            new ReorderStopsRequest([third.Id, first.Id, second.Id]));
        firstPut.StatusCode.Should().Be(HttpStatusCode.OK);
        var afterFirstReorder = await ReadDraftAsync(owner, path);
        afterFirstReorder.Stops.Select(stop => (stop.Id, stop.Position)).Should().Equal(
            (third.Id, 1),
            (first.Id, 2),
            (second.Id, 3));

        using var secondPut = await owner.PutAsJsonAsync(
            $"{path}/stops/order",
            new ReorderStopsRequest([second.Id, third.Id, first.Id]));
        secondPut.StatusCode.Should().Be(HttpStatusCode.OK);
        var afterSecondReorder = await ReadDraftAsync(owner, path);
        afterSecondReorder.Stops.Select(stop => (stop.Id, stop.Position)).Should().Equal(
            (second.Id, 1),
            (third.Id, 2),
            (first.Id, 3));

        var fourth = await AddStopAsync(owner, path, new("Castle", "North gate", 43.2, 13.1));
        fourth.Position.Should().Be(4);
        (await ReadDraftAsync(owner, path)).Stops.Select(stop => (stop.Id, stop.Position)).Should().Equal(
            (second.Id, 1),
            (third.Id, 2),
            (first.Id, 3),
            (fourth.Id, 4));
    }

    [Fact]
    [Trait("AC", "AC03")]
    public async Task US03_AC03_PutStopsOrder_DuplicateStopId_Returns400AndLeavesStoredOrderUnchanged()
    {
        using var owner = fixture.CreateClientWithHeaders("owner", "Editor");
        var path = await CreateDraftAsync(owner);
        var (first, second, third) = await AddThreeStopsAsync(owner, path);

        using var response = await owner.PutAsJsonAsync(
            $"{path}/stops/order",
            new ReorderStopsRequest([first.Id, first.Id, second.Id, third.Id]));

        await AssertProblemAsync(response, HttpStatusCode.BadRequest, "stops.order.duplicate");
        (await ReadDraftAsync(owner, path)).Stops.Select(stop => (stop.Id, stop.Position)).Should().Equal(
            (first.Id, 1),
            (second.Id, 2),
            (third.Id, 3));
    }

    [Fact]
    [Trait("AC", "AC03")]
    public async Task US03_AC03_PutStopsOrder_ForeignOrUnknownStopId_Returns400AndLeavesStoredOrderUnchanged()
    {
        using var owner = fixture.CreateClientWithHeaders("owner", "Editor");
        var path = await CreateDraftAsync(owner);
        var otherPath = await CreateDraftAsync(owner);
        var (first, second, third) = await AddThreeStopsAsync(owner, path);
        var foreignStop = await AddStopAsync(owner, otherPath, new("Foreign", "Other itinerary", 42.1, 12.2));

        using var foreignResponse = await owner.PutAsJsonAsync(
            $"{path}/stops/order",
            new ReorderStopsRequest([first.Id, foreignStop.Id, third.Id]));
        using var unknownResponse = await owner.PutAsJsonAsync(
            $"{path}/stops/order",
            new ReorderStopsRequest([first.Id, second.Id, third.Id, Guid.NewGuid()]));

        await AssertProblemAsync(foreignResponse, HttpStatusCode.BadRequest, "stops.order.unknown_stop");
        await AssertProblemAsync(unknownResponse, HttpStatusCode.BadRequest, "stops.order.unknown_stop");
        (await ReadDraftAsync(owner, path)).Stops.Select(stop => (stop.Id, stop.Position)).Should().Equal(
            (first.Id, 1),
            (second.Id, 2),
            (third.Id, 3));
    }

    [Fact]
    [Trait("AC", "AC03")]
    public async Task US03_AC03_PutStopsOrder_OmittedStopOrEmptyOrNullOrMalformedBody_Returns400WithoutChangingOrder()
    {
        using var owner = fixture.CreateClientWithHeaders("owner", "Editor");
        var path = await CreateDraftAsync(owner);
        var (first, second, third) = await AddThreeStopsAsync(owner, path);

        using var omitted = await owner.PutAsJsonAsync(
            $"{path}/stops/order",
            new ReorderStopsRequest([first.Id, third.Id]));
        using var emptyList = await owner.PutAsJsonAsync(
            $"{path}/stops/order",
            new ReorderStopsRequest([]));
        using var emptyObject = await owner.PutAsync(
            $"{path}/stops/order",
            new StringContent("{}", Encoding.UTF8, "application/json"));
        using var nullList = await owner.PutAsync(
            $"{path}/stops/order",
            new StringContent("""{"stopIds":null}""", Encoding.UTF8, "application/json"));
        using var invalidGuid = await owner.PutAsync(
            $"{path}/stops/order",
            new StringContent("""{"stopIds":["not-a-guid"]}""", Encoding.UTF8, "application/json"));
        using var malformedJson = await owner.PutAsync(
            $"{path}/stops/order",
            new StringContent("""{"stopIds":[""", Encoding.UTF8, "application/json"));

        await AssertProblemAsync(omitted, HttpStatusCode.BadRequest, "stops.order.missing_stops");
        await AssertProblemAsync(emptyList, HttpStatusCode.BadRequest, "stops.order.missing_stops");
        await AssertProblemAsync(emptyObject, HttpStatusCode.BadRequest, "stops.order.required");
        await AssertProblemAsync(nullList, HttpStatusCode.BadRequest, "stops.order.required");
        await AssertProblemAsync(invalidGuid, HttpStatusCode.BadRequest);
        await AssertProblemAsync(malformedJson, HttpStatusCode.BadRequest);

        (await ReadDraftAsync(owner, path)).Stops.Select(stop => (stop.Id, stop.Position)).Should().Equal(
            (first.Id, 1),
            (second.Id, 2),
            (third.Id, 3));
    }

    [Fact]
    [Trait("AC", "AC04")]
    public async Task US03_AC04_PutStopsOrder_ValidReorder_RecalculatesConsecutiveRouteSegments()
    {
        using var owner = fixture.CreateClientWithHeaders("owner", "Editor");
        var path = await CreateDraftAsync(owner);
        var (first, second, third) = await AddThreeStopsAsync(owner, path);

        (await ReadDraftAsync(owner, path)).Segments.Should().Equal(
            new RouteSegmentResponse(first.Id, second.Id),
            new RouteSegmentResponse(second.Id, third.Id));

        using var response = await owner.PutAsJsonAsync(
            $"{path}/stops/order",
            new ReorderStopsRequest([third.Id, first.Id, second.Id]));

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var fromPut = (await response.Content.ReadFromJsonAsync<ItineraryResponse>())!;
        var expectedSegments = new[]
        {
            new RouteSegmentResponse(third.Id, first.Id),
            new RouteSegmentResponse(first.Id, second.Id)
        };
        fromPut.Segments.Should().Equal(expectedSegments);
        (await ReadDraftAsync(owner, path)).Segments.Should().Equal(expectedSegments);
    }

    [Fact]
    [Trait("AC", "AC05")]
    public async Task US03_AC05_PutStopsOrder_ValidReorder_PreservesDescriptiveAndGeographicData()
    {
        using var owner = fixture.CreateClientWithHeaders("owner", "Editor");
        var path = await CreateDraftAsync(owner);
        var (first, second, third) = await AddThreeStopsAsync(owner, path);

        using var response = await owner.PutAsJsonAsync(
            $"{path}/stops/order",
            new ReorderStopsRequest([second.Id, third.Id, first.Id]));

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var draft = await ReadDraftAsync(owner, path);
        draft.Stops.Should().Equal(
            second with { Position = 1 },
            third with { Position = 2 },
            first with { Position = 3 });

        (await owner.GetFromJsonAsync<FixedStopResponse>($"{path}/stops/{first.Id}"))
            .Should().Be(first with { Position = 3 });
        (await owner.GetFromJsonAsync<FixedStopResponse>($"{path}/stops/{second.Id}"))
            .Should().Be(second with { Position = 1 });
        (await owner.GetFromJsonAsync<FixedStopResponse>($"{path}/stops/{third.Id}"))
            .Should().Be(third with { Position = 2 });
    }

    private static async Task<string> CreateDraftAsync(HttpClient client)
    {
        using var response = await client.PostAsJsonAsync("/api/editor/itineraries",
            new CreateItineraryRequest("Abbeys", "Heritage", "Walking route", "Marche"));
        response.StatusCode.Should().Be(HttpStatusCode.Created);
        return response.Headers.Location!.ToString();
    }

    private static async Task<FixedStopResponse> AddStopAsync(
        HttpClient client, string path, FixedStopRequest request)
    {
        using var response = await client.PostAsJsonAsync($"{path}/stops", request);
        response.StatusCode.Should().Be(HttpStatusCode.Created);
        return (await response.Content.ReadFromJsonAsync<FixedStopResponse>())!;
    }

    private static async Task<(FixedStopResponse First, FixedStopResponse Second, FixedStopResponse Third)>
        AddThreeStopsAsync(HttpClient client, string path)
    {
        var first = await AddStopAsync(client, path,
            new("Abbey of Chiaravalle", "Romanesque abbey", 43.6011, 13.3144));
        var second = await AddStopAsync(client, path,
            new("Jesi Piazza", "Historic square with fountain", 43.5227, 13.2439));
        var third = await AddStopAsync(client, path,
            new("Fabriano Cathedral", "Cathedral entrance", 43.3358, 12.9056));
        return (first, second, third);
    }

    private static async Task<ItineraryResponse> ReadDraftAsync(HttpClient client, string path) =>
        (await client.GetFromJsonAsync<ItineraryResponse>(path))!;

    private static async Task AssertProblemAsync(
        HttpResponseMessage response, HttpStatusCode status, string? code = null)
    {
        response.StatusCode.Should().Be(status);
        response.Content.Headers.ContentType!.MediaType.Should().Be("application/problem+json");
        if (code is not null)
        {
            var problem = await response.Content.ReadFromJsonAsync<JsonElement>();
            problem.GetProperty("errors")
                .EnumerateArray()
                .Select(error => error.GetProperty("code").GetString())
                .Should().Contain(code);
        }
    }
}
