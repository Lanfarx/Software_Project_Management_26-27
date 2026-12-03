using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using TouristItineraries.Application.Itineraries;
using TouristItineraries.Domain.Common;
using TouristItineraries.Domain.Itineraries;
using TouristItineraries.Infrastructure.Persistence;
using TouristItineraries.Tests.Integration.Fixtures;
using Xunit;

namespace TouristItineraries.Tests.Integration.Itineraries;

[Collection("Postgres")]
[Trait("Story", "US04")]
public sealed class Us04PublishItineraryTests(PostgresApiFixture fixture) : IAsyncLifetime
{
    public Task InitializeAsync() => fixture.ResetDatabaseAsync();
    public Task DisposeAsync() => Task.CompletedTask;

    [Fact]
    [Trait("AC", "AC01")]
    public async Task US04_AC01_PostPublish_WithTwoValidStops_Returns200AndPersistsPublished()
    {
        using var editor = fixture.CreateClientWithHeaders("editor-1", "Editor");
        var draft = await CreateDraftAsync(editor);
        await AddStopAsync(editor, draft.Id, "Duomo", "Cathedral square", 43.7731, 11.2560);
        await AddStopAsync(editor, draft.Id, "Ponte Vecchio", "Historic bridge", 43.7680, 11.2531);

        using var response = await editor.PostAsync($"/api/editor/itineraries/{draft.Id}/publish", null);

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var published = (await response.Content.ReadFromJsonAsync<ItineraryResponse>())!;
        published.Status.Should().Be(nameof(ItineraryStatus.Published));
        published.PublishedAtUtc.Should().NotBeNull();
        published.ParticipationStatus.Should().Be(nameof(ParticipationStatus.Closed));
        published.Stops.Select(s => s.Position).Should().Equal(1, 2);
        published.Segments.Should().ContainSingle();

        var persisted = await ReadItineraryFromDatabaseAsync(draft.Id);
        persisted.Status.Should().Be(ItineraryStatus.Published);
        persisted.PublishedAtUtc.Should().NotBeNull();
    }

    [Fact]
    [Trait("AC", "AC02")]
    public async Task US04_AC02_PostPublish_AlreadyPublishedAndConcurrentPublish_Returns409()
    {
        using var editor = fixture.CreateClientWithHeaders("editor-1", "Editor");
        var firstDraft = await CreateDraftWithTwoStopsAsync(editor);

        using var firstPublish = await editor.PostAsync($"/api/editor/itineraries/{firstDraft.Id}/publish", null);
        firstPublish.StatusCode.Should().Be(HttpStatusCode.OK);
        var publishedAtBefore = (await ReadItineraryFromDatabaseAsync(firstDraft.Id)).PublishedAtUtc;
        publishedAtBefore.Should().NotBeNull();

        using var duplicatePublish = await editor.PostAsync($"/api/editor/itineraries/{firstDraft.Id}/publish", null);
        await AssertProblemContainsAsync(duplicatePublish, HttpStatusCode.Conflict, "itinerary.already_published");
        (await ReadItineraryFromDatabaseAsync(firstDraft.Id)).PublishedAtUtc.Should().Be(publishedAtBefore);

        var secondDraft = await CreateDraftWithTwoStopsAsync(editor);
        using var scopeA = fixture.Services.CreateScope();
        using var scopeB = fixture.Services.CreateScope();
        var storeA = scopeA.ServiceProvider.GetRequiredService<IItineraryStore>();
        var storeB = scopeB.ServiceProvider.GetRequiredService<IItineraryStore>();
        var instanceA = (await storeA.FindForUpdateAsync(secondDraft.Id, default))!;
        var instanceB = (await storeB.FindForUpdateAsync(secondDraft.Id, default))!;

        var now = DateTimeOffset.UtcNow;
        instanceA.Publish(now).IsSuccess.Should().BeTrue();
        instanceB.Publish(now.AddSeconds(1)).IsSuccess.Should().BeTrue();
        (await storeA.SaveChangesAsync(instanceA, default)).IsSuccess.Should().BeTrue();
        var collision = await storeB.SaveChangesAsync(instanceB, default);

        collision.IsFailure.Should().BeTrue();
        collision.Errors.Should().ContainSingle(e =>
            e.Type == ErrorType.Conflict && e.Code == "itinerary.concurrent_change");
    }

    [Theory]
    [InlineData(null, "Editor", false, HttpStatusCode.Unauthorized, "auth.unauthorized")]
    [InlineData("   ", "Editor", false, HttpStatusCode.Unauthorized, "auth.unauthorized")]
    [InlineData("operator-1", "Operator", false, HttpStatusCode.Forbidden, "auth.forbidden")]
    [InlineData("editor-2", "Editor", false, HttpStatusCode.Forbidden, "itinerary.forbidden")]
    [InlineData("editor-1", "Editor", true, HttpStatusCode.NotFound, "itinerary.not_found")]
    [Trait("AC", "AC02")]
    public async Task US04_AC02_PostPublish_UnauthorizedForbiddenOrUnknownId_ReturnsExpectedProblemDetails(
        string? editorId,
        string? role,
        bool unknownId,
        HttpStatusCode expectedStatus,
        string expectedCode)
    {
        using var owner = fixture.CreateClientWithHeaders("editor-1", "Editor");
        var draft = await CreateDraftWithTwoStopsAsync(owner);
        using var caller = fixture.CreateClientWithHeaders(editorId, role);

        using var response = await caller.PostAsync(
            $"/api/editor/itineraries/{(unknownId ? Guid.NewGuid() : draft.Id)}/publish",
            null);

        await AssertProblemContainsAsync(response, expectedStatus, expectedCode);
        var persisted = await ReadItineraryFromDatabaseAsync(draft.Id);
        persisted.Status.Should().Be(ItineraryStatus.Draft);
        persisted.PublishedAtUtc.Should().BeNull();
    }

    [Fact]
    [Trait("AC", "AC03")]
    public async Task US04_AC03_GetPublicCatalogAndDetail_ShowsPublishedAndHidesDraftsWith404()
    {
        using var editor = fixture.CreateClientWithHeaders("editor-1", "Editor");
        using var tourist = fixture.CreateClient();

        var longDescription = new string('A', 220);
        var publishedDraft = await CreateDraftAsync(editor, "Published Route", "Art", longDescription);
        await AddStopAsync(editor, publishedDraft.Id, "Stop One", "First landmark", 43.77, 11.25);
        await AddStopAsync(editor, publishedDraft.Id, "Stop Two", "Second landmark", 43.76, 11.26);
        var unpublishedDraft = await CreateDraftWithTwoStopsAsync(editor, "Hidden Draft");

        var emptyCatalog = (await tourist.GetFromJsonAsync<PublicCatalogResponse>("/api/itineraries"))!;
        emptyCatalog.Items.Should().BeEmpty();
        emptyCatalog.Message.Should().NotBeNullOrWhiteSpace();
        await AssertProblemContainsAsync(
            await tourist.GetAsync($"/api/itineraries/{publishedDraft.Id}"),
            HttpStatusCode.NotFound,
            "itinerary.not_found");

        using var publishResponse = await editor.PostAsync($"/api/editor/itineraries/{publishedDraft.Id}/publish", null);
        publishResponse.StatusCode.Should().Be(HttpStatusCode.OK);

        var catalog = (await tourist.GetFromJsonAsync<PublicCatalogResponse>("/api/itineraries"))!;
        catalog.Message.Should().BeNull();
        catalog.Items.Should().ContainSingle(item => item.Id == publishedDraft.Id);
        catalog.Items[0].Title.Should().Be("Published Route");
        catalog.Items[0].ShortDescription.Should().HaveLength(PublishedItinerarySummary.ShortDescriptionMaxLength);
        catalog.Items[0].ShortDescription.Should().EndWith("...");

        using var detailResponse = await tourist.GetAsync($"/api/itineraries/{publishedDraft.Id}");
        detailResponse.StatusCode.Should().Be(HttpStatusCode.OK);
        var rawJson = await detailResponse.Content.ReadAsStringAsync();
        using (var doc = JsonDocument.Parse(rawJson))
        {
            doc.RootElement.TryGetProperty("responsibleEditorId", out _).Should().BeFalse();
            doc.RootElement.TryGetProperty("createdAtUtc", out _).Should().BeFalse();
            doc.RootElement.TryGetProperty("updatedAtUtc", out _).Should().BeFalse();
            doc.RootElement.TryGetProperty("status", out _).Should().BeFalse();
            doc.RootElement.TryGetProperty("participationStatus", out _).Should().BeFalse();
        }

        var detail = JsonSerializer.Deserialize<PublishedItineraryDetailResponse>(
            rawJson,
            new JsonSerializerOptions { PropertyNameCaseInsensitive = true })!;
        detail.Description.Should().Be(longDescription);
        detail.Stops.Should().HaveCount(2);
        detail.Segments.Should().ContainSingle();

        await AssertProblemContainsAsync(
            await tourist.GetAsync($"/api/itineraries/{unpublishedDraft.Id}"),
            HttpStatusCode.NotFound,
            "itinerary.not_found");
        await AssertProblemContainsAsync(
            await tourist.GetAsync($"/api/itineraries/{Guid.NewGuid()}"),
            HttpStatusCode.NotFound,
            "itinerary.not_found");
    }

    [Fact]
    [Trait("AC", "AC04")]
    public async Task US04_AC04_GetPublicDetail_ReturnsReorderedStopsInSavedOrderAndBlocksPostPublishEdits()
    {
        using var editor = fixture.CreateClientWithHeaders("editor-1", "Editor");
        using var tourist = fixture.CreateClient();

        var draft = await CreateDraftAsync(editor, "Ordered Heritage Trail");
        var stopA = await AddStopAsync(editor, draft.Id, "Stop A", "First added", 43.10, 13.10);
        var stopB = await AddStopAsync(editor, draft.Id, "Stop B", "Second added", 43.20, 13.20);
        var stopC = await AddStopAsync(editor, draft.Id, "Stop C", "Third added", 43.30, 13.30);

        using var reorderResponse = await editor.PutAsJsonAsync(
            $"/api/editor/itineraries/{draft.Id}/stops/order",
            new ReorderStopsRequest([stopC.Id, stopA.Id, stopB.Id]));
        reorderResponse.StatusCode.Should().Be(HttpStatusCode.OK);

        using var publishResponse = await editor.PostAsync($"/api/editor/itineraries/{draft.Id}/publish", null);
        publishResponse.StatusCode.Should().Be(HttpStatusCode.OK);

        var detail = (await tourist.GetFromJsonAsync<PublishedItineraryDetailResponse>($"/api/itineraries/{draft.Id}"))!;
        detail.Stops.Select(s => (s.Id, s.Name, s.Position, s.Latitude, s.Longitude)).Should().Equal(
            (stopC.Id, "Stop C", 1, 43.30, 13.30),
            (stopA.Id, "Stop A", 2, 43.10, 13.10),
            (stopB.Id, "Stop B", 3, 43.20, 13.20));
        detail.Segments.Should().Equal(
            new RouteSegmentResponse(stopC.Id, stopA.Id),
            new RouteSegmentResponse(stopA.Id, stopB.Id));

        await AssertProblemContainsAsync(
            await editor.PostAsJsonAsync(
                $"/api/editor/itineraries/{draft.Id}/stops",
                new FixedStopRequest("Extra", "Blocked", 43.40, 13.40)),
            HttpStatusCode.Conflict,
            "itinerary.not_draft");
        await AssertProblemContainsAsync(
            await editor.PutAsJsonAsync(
                $"/api/editor/itineraries/{draft.Id}/stops/{stopA.Id}",
                new FixedStopRequest("Edited", "Blocked", 43.40, 13.40)),
            HttpStatusCode.Conflict,
            "itinerary.not_draft");
        await AssertProblemContainsAsync(
            await editor.PutAsJsonAsync(
                $"/api/editor/itineraries/{draft.Id}/stops/order",
                new ReorderStopsRequest([stopA.Id, stopB.Id, stopC.Id])),
            HttpStatusCode.Conflict,
            "itinerary.not_draft");

        var afterMutations = (await tourist.GetFromJsonAsync<PublishedItineraryDetailResponse>($"/api/itineraries/{draft.Id}"))!;
        afterMutations.Stops.Select(s => s.Id).Should().Equal(stopC.Id, stopA.Id, stopB.Id);
    }

    [Fact]
    [Trait("AC", "AC05")]
    public async Task US04_AC05_PostPublish_UnmetPrerequisites_Returns400WithAllShortcomingsAndLeavesDraftUnchanged()
    {
        using var editor = fixture.CreateClientWithHeaders("editor-1", "Editor");
        using var tourist = fixture.CreateClient();

        var zeroStops = await CreateDraftAsync(editor, "Zero Stops");
        await AssertProblemContainsAsync(
            await editor.PostAsync($"/api/editor/itineraries/{zeroStops.Id}/publish", null),
            HttpStatusCode.BadRequest,
            "itinerary.publish.insufficient_stops");

        await AddStopAsync(editor, zeroStops.Id, "Only Stop", "Lonely stop", 43.5, 13.5);
        await AssertProblemContainsAsync(
            await editor.PostAsync($"/api/editor/itineraries/{zeroStops.Id}/publish", null),
            HttpStatusCode.BadRequest,
            "itinerary.publish.insufficient_stops");

        var corrupted = await CreateDraftWithTwoStopsAsync(editor, "Corrupted");
        var corruptedStops = (await editor.GetFromJsonAsync<ItineraryResponse>($"/api/editor/itineraries/{corrupted.Id}"))!.Stops;
        using (var scope = fixture.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            await db.Database.ExecuteSqlInterpolatedAsync(
                $"UPDATE itineraries SET title = '   ', description = '' WHERE id = {corrupted.Id}");
            await db.Database.ExecuteSqlInterpolatedAsync(
                $"UPDATE fixed_stops SET name = ' ' WHERE id = {corruptedStops[1].Id}");
        }

        using var corruptedPublish = await editor.PostAsync($"/api/editor/itineraries/{corrupted.Id}/publish", null);
        await AssertProblemContainsAsync(
            corruptedPublish,
            HttpStatusCode.BadRequest,
            "itinerary.title.required",
            "itinerary.description.required",
            "stop.name.required",
            "itinerary.publish.insufficient_stops");

        var persisted = await ReadItineraryFromDatabaseAsync(corrupted.Id);
        persisted.Status.Should().Be(ItineraryStatus.Draft);
        persisted.PublishedAtUtc.Should().BeNull();
        (await tourist.GetFromJsonAsync<PublicCatalogResponse>("/api/itineraries"))!.Items.Should().BeEmpty();
    }

    [Fact]
    [Trait("AC", "AC06")]
    public async Task US04_AC06_PostPublish_LeavesParticipationStatusClosedInDatabase()
    {
        using var editor = fixture.CreateClientWithHeaders("editor-1", "Editor");
        var draft = await CreateDraftWithTwoStopsAsync(editor);

        using var publishResponse = await editor.PostAsync($"/api/editor/itineraries/{draft.Id}/publish", null);
        publishResponse.StatusCode.Should().Be(HttpStatusCode.OK);
        var body = (await publishResponse.Content.ReadFromJsonAsync<ItineraryResponse>())!;
        body.ParticipationStatus.Should().Be(nameof(ParticipationStatus.Closed));

        var reopened = (await editor.GetFromJsonAsync<ItineraryResponse>($"/api/editor/itineraries/{draft.Id}"))!;
        reopened.ParticipationStatus.Should().Be(nameof(ParticipationStatus.Closed));

        var persisted = await ReadItineraryFromDatabaseAsync(draft.Id);
        persisted.ParticipationStatus.Should().Be(ParticipationStatus.Closed);
    }

    private static async Task<ItineraryResponse> CreateDraftAsync(
        HttpClient client,
        string title = "Abbeys Route",
        string theme = "Heritage",
        string description = "Historic walking route through hillside abbeys.")
    {
        using var response = await client.PostAsJsonAsync(
            "/api/editor/itineraries",
            new CreateItineraryRequest(title, theme, description, "Marche", "Walking", "3 hours"));
        response.StatusCode.Should().Be(HttpStatusCode.Created);
        return (await response.Content.ReadFromJsonAsync<ItineraryResponse>())!;
    }

    private static async Task<ItineraryResponse> CreateDraftWithTwoStopsAsync(
        HttpClient client,
        string title = "Abbeys Route")
    {
        var draft = await CreateDraftAsync(client, title);
        await AddStopAsync(client, draft.Id, "Abbey", "Main cloister", 43.21, 13.45);
        await AddStopAsync(client, draft.Id, "Belvedere", "Valley viewpoint", 43.25, 13.48);
        return draft;
    }

    private static async Task<FixedStopResponse> AddStopAsync(
        HttpClient client,
        Guid itineraryId,
        string name,
        string description,
        double latitude,
        double longitude)
    {
        using var response = await client.PostAsJsonAsync(
            $"/api/editor/itineraries/{itineraryId}/stops",
            new FixedStopRequest(name, description, latitude, longitude));
        response.StatusCode.Should().Be(HttpStatusCode.Created);
        return (await response.Content.ReadFromJsonAsync<FixedStopResponse>())!;
    }

    private async Task<Itinerary> ReadItineraryFromDatabaseAsync(Guid id)
    {
        using var scope = fixture.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        return await db.Itineraries.AsNoTracking().SingleAsync(x => x.Id == id);
    }

    private static async Task AssertProblemContainsAsync(
        HttpResponseMessage response,
        HttpStatusCode expectedStatus,
        params string[] expectedCodes)
    {
        using (response)
        {
            response.StatusCode.Should().Be(expectedStatus);
            response.Content.Headers.ContentType!.MediaType.Should().Be("application/problem+json");
            using var json = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
            var codes = json.RootElement.GetProperty("errors")
                .EnumerateArray()
                .Select(e => e.GetProperty("code").GetString())
                .ToArray();
            codes.Should().Contain(expectedCodes);
        }
    }
}
