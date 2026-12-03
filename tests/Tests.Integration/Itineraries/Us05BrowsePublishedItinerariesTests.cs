using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using FluentAssertions;
using TouristItineraries.Application.Itineraries;
using TouristItineraries.Tests.Integration.Fixtures;
using Xunit;

namespace TouristItineraries.Tests.Integration.Itineraries;

[Collection("Postgres")]
[Trait("Story", "US05")]
public sealed class Us05BrowsePublishedItinerariesTests(PostgresApiFixture fixture) : IAsyncLifetime
{
    public Task InitializeAsync() => fixture.ResetDatabaseAsync();
    public Task DisposeAsync() => Task.CompletedTask;

    [Fact]
    [Trait("AC", "AC01")]
    public async Task US05_AC01_PublicEndpoints_WithoutAuthenticationHeadersOrWithTouristRole_Return200()
    {
        using var editor = fixture.CreateClientWithHeaders("editor-1", "Editor");
        var published = await CreatePublishedItineraryAsync(editor, "Coastal Path", "Nature", "Conero cliff path.");

        using var anonymous = fixture.CreateClient();
        using var listAnon = await anonymous.GetAsync("/api/itineraries");
        using var detailAnon = await anonymous.GetAsync($"/api/itineraries/{published.Id}");

        listAnon.StatusCode.Should().Be(HttpStatusCode.OK);
        detailAnon.StatusCode.Should().Be(HttpStatusCode.OK);
        var catalog = (await listAnon.Content.ReadFromJsonAsync<PublicCatalogResponse>())!;
        catalog.Items.Should().ContainSingle(item => item.Id == published.Id);

        using var touristHeaders = fixture.CreateClientWithHeaders(null, "Tourist");
        using var listTourist = await touristHeaders.GetAsync("/api/itineraries");
        using var detailTourist = await touristHeaders.GetAsync($"/api/itineraries/{published.Id}");

        listTourist.StatusCode.Should().Be(HttpStatusCode.OK);
        detailTourist.StatusCode.Should().Be(HttpStatusCode.OK);
    }

    [Fact]
    [Trait("AC", "AC02")]
    public async Task US05_AC02_GetPublicCatalog_MixedDraftAndPublished_ReturnsOnlyPublishedSummariesInDeterministicOrder()
    {
        using var editor = fixture.CreateClientWithHeaders("editor-1", "Editor");
        var exact200 = new string('B', PublishedItinerarySummary.ShortDescriptionMaxLength);
        var over200 = new string('A', PublishedItinerarySummary.ShortDescriptionMaxLength + 30);

        var draft = await CreateDraftWithTwoStopsAsync(editor, "Draft Route", "Art", "Should remain hidden.");
        var firstPublished = await CreatePublishedItineraryAsync(editor, "First Published", "History", exact200);
        var secondPublished = await CreatePublishedItineraryAsync(editor, "Second Published", "Food", over200);

        using var tourist = fixture.CreateClient();
        using var response = await tourist.GetAsync("/api/itineraries");
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var rawJson = await response.Content.ReadAsStringAsync();
        using (var doc = JsonDocument.Parse(rawJson))
        {
            var items = doc.RootElement.GetProperty("items");
            items.GetArrayLength().Should().Be(2);
            foreach (var item in items.EnumerateArray())
            {
                item.TryGetProperty("id", out _).Should().BeTrue();
                item.TryGetProperty("title", out _).Should().BeTrue();
                item.TryGetProperty("theme", out _).Should().BeTrue();
                item.TryGetProperty("shortDescription", out _).Should().BeTrue();
                item.TryGetProperty("geographicArea", out _).Should().BeTrue();
                item.TryGetProperty("responsibleEditorId", out _).Should().BeFalse();
                item.TryGetProperty("status", out _).Should().BeFalse();
                item.TryGetProperty("participationStatus", out _).Should().BeFalse();
                item.TryGetProperty("createdAtUtc", out _).Should().BeFalse();
                item.TryGetProperty("updatedAtUtc", out _).Should().BeFalse();
            }
        }

        var catalog = JsonSerializer.Deserialize<PublicCatalogResponse>(
            rawJson,
            new JsonSerializerOptions { PropertyNameCaseInsensitive = true })!;
        catalog.Message.Should().BeNull();
        catalog.Items.Select(x => x.Id).Should().Equal(secondPublished.Id, firstPublished.Id);
        catalog.Items.Should().NotContain(x => x.Id == draft.Id);

        catalog.Items[0].Title.Should().Be("Second Published");
        catalog.Items[0].Theme.Should().Be("Food");
        catalog.Items[0].ShortDescription.Should().HaveLength(PublishedItinerarySummary.ShortDescriptionMaxLength);
        catalog.Items[0].ShortDescription.Should().EndWith("...");

        catalog.Items[1].Title.Should().Be("First Published");
        catalog.Items[1].Theme.Should().Be("History");
        catalog.Items[1].ShortDescription.Should().Be(exact200);
        catalog.Items[1].ShortDescription.Should().NotEndWith("...");
    }

    [Fact]
    [Trait("AC", "AC03")]
    public async Task US05_AC03_GetPublicDetail_ReturnsFullDescriptionOrderedStopsCoordinatesAndMapSegments()
    {
        using var editor = fixture.CreateClientWithHeaders("editor-1", "Editor");
        var fullDescription = new string('C', 250);
        var draft = await CreateDraftAsync(editor, "Marche Abbeys", "Heritage", fullDescription);
        var stopA = await AddStopAsync(editor, draft.Id, "Chiaravalle", "Romanesque abbey", 43.6011, 13.3144);
        var stopB = await AddStopAsync(editor, draft.Id, "Jesi Piazza", "Historic square", 43.5227, 13.2439);
        var stopC = await AddStopAsync(editor, draft.Id, "Fabriano Cathedral", "Cathedral entrance", 43.3358, 12.9056);

        using var reorderResponse = await editor.PutAsJsonAsync(
            $"/api/editor/itineraries/{draft.Id}/stops/order",
            new ReorderStopsRequest([stopC.Id, stopA.Id, stopB.Id]));
        reorderResponse.StatusCode.Should().Be(HttpStatusCode.OK);

        using var publishResponse = await editor.PostAsync($"/api/editor/itineraries/{draft.Id}/publish", null);
        publishResponse.StatusCode.Should().Be(HttpStatusCode.OK);

        using var tourist = fixture.CreateClient();
        using var detailResponse = await tourist.GetAsync($"/api/itineraries/{draft.Id}");
        detailResponse.StatusCode.Should().Be(HttpStatusCode.OK);

        var rawJson = await detailResponse.Content.ReadAsStringAsync();
        using (var doc = JsonDocument.Parse(rawJson))
        {
            doc.RootElement.TryGetProperty("responsibleEditorId", out _).Should().BeFalse();
            doc.RootElement.TryGetProperty("status", out _).Should().BeFalse();
            doc.RootElement.TryGetProperty("participationStatus", out _).Should().BeFalse();
            doc.RootElement.TryGetProperty("createdAtUtc", out _).Should().BeFalse();
            doc.RootElement.TryGetProperty("updatedAtUtc", out _).Should().BeFalse();
        }

        var detail = JsonSerializer.Deserialize<PublishedItineraryDetailResponse>(
            rawJson,
            new JsonSerializerOptions { PropertyNameCaseInsensitive = true })!;
        detail.Description.Should().Be(fullDescription);
        detail.Title.Should().Be("Marche Abbeys");
        detail.Theme.Should().Be("Heritage");
        detail.GeographicArea.Should().Be("Marche");
        detail.PublishedAtUtc.Should().NotBeNull();

        detail.Stops.Select(s => (s.Id, s.Name, s.Position, s.Latitude, s.Longitude)).Should().Equal(
            (stopC.Id, "Fabriano Cathedral", 1, 43.3358, 12.9056),
            (stopA.Id, "Chiaravalle", 2, 43.6011, 13.3144),
            (stopB.Id, "Jesi Piazza", 3, 43.5227, 13.2439));
        detail.Segments.Should().Equal(
            new RouteSegmentResponse(stopC.Id, stopA.Id),
            new RouteSegmentResponse(stopA.Id, stopB.Id));
        detail.MapSegments.Should().Equal(
            new MapSegmentResponse(1, stopC.Id, stopA.Id, 43.3358, 12.9056, 43.6011, 13.3144),
            new MapSegmentResponse(2, stopA.Id, stopB.Id, 43.6011, 13.3144, 43.5227, 13.2439));
    }

    [Fact]
    [Trait("AC", "AC04")]
    public async Task US05_AC04_GetPublicViews_ExcludeDraftItinerariesAndReturn404OnDraftUnknownOrMalformedId()
    {
        using var editor = fixture.CreateClientWithHeaders("editor-1", "Editor");
        var draft = await CreateDraftWithTwoStopsAsync(editor, "Private Draft", "Art", "Must not be browsable.");

        using var tourist = fixture.CreateClient();
        var catalog = (await tourist.GetFromJsonAsync<PublicCatalogResponse>("/api/itineraries"))!;
        catalog.Items.Should().NotContain(x => x.Id == draft.Id);

        await AssertNotFoundProblemAsync(await tourist.GetAsync($"/api/itineraries/{draft.Id}"), checkCode: true);
        await AssertNotFoundProblemAsync(await editor.GetAsync($"/api/itineraries/{draft.Id}"), checkCode: true);
        await AssertNotFoundProblemAsync(await tourist.GetAsync($"/api/itineraries/{Guid.NewGuid()}"), checkCode: true);
        await AssertNotFoundProblemAsync(await tourist.GetAsync("/api/itineraries/not-a-guid"), checkCode: false);
    }

    [Fact]
    [Trait("AC", "AC05")]
    public async Task US05_AC05_GetPublicCatalog_WhenEmptyOrOnlyDraftsExist_Returns200WithEmptyItemsAndExplanation()
    {
        using var tourist = fixture.CreateClient();
        using var emptyResponse = await tourist.GetAsync("/api/itineraries");
        emptyResponse.StatusCode.Should().Be(HttpStatusCode.OK);

        var emptyCatalog = (await emptyResponse.Content.ReadFromJsonAsync<PublicCatalogResponse>())!;
        emptyCatalog.Items.Should().BeEmpty();
        emptyCatalog.Message.Should().Be("No published itineraries are currently available.");

        using var editor = fixture.CreateClientWithHeaders("editor-1", "Editor");
        await CreateDraftWithTwoStopsAsync(editor, "Only Draft", "Nature", "Still unpublished.");

        var draftOnlyCatalog = (await tourist.GetFromJsonAsync<PublicCatalogResponse>("/api/itineraries"))!;
        draftOnlyCatalog.Items.Should().BeEmpty();
        draftOnlyCatalog.Message.Should().Be("No published itineraries are currently available.");
    }

    private static async Task<ItineraryResponse> CreateDraftAsync(
        HttpClient client,
        string title,
        string theme,
        string description)
    {
        using var response = await client.PostAsJsonAsync(
            "/api/editor/itineraries",
            new CreateItineraryRequest(title, theme, description, "Marche", "Walking", "3 hours"));
        response.StatusCode.Should().Be(HttpStatusCode.Created);
        return (await response.Content.ReadFromJsonAsync<ItineraryResponse>())!;
    }

    private static async Task<ItineraryResponse> CreateDraftWithTwoStopsAsync(
        HttpClient client,
        string title,
        string theme,
        string description)
    {
        var draft = await CreateDraftAsync(client, title, theme, description);
        await AddStopAsync(client, draft.Id, "Stop 1", "First stop", 43.21, 13.45);
        await AddStopAsync(client, draft.Id, "Stop 2", "Second stop", 43.25, 13.48);
        return draft;
    }

    private static async Task<ItineraryResponse> CreatePublishedItineraryAsync(
        HttpClient client,
        string title,
        string theme,
        string description)
    {
        var draft = await CreateDraftWithTwoStopsAsync(client, title, theme, description);
        using var publishResponse = await client.PostAsync($"/api/editor/itineraries/{draft.Id}/publish", null);
        publishResponse.StatusCode.Should().Be(HttpStatusCode.OK);
        return (await publishResponse.Content.ReadFromJsonAsync<ItineraryResponse>())!;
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

    private static async Task AssertNotFoundProblemAsync(HttpResponseMessage response, bool checkCode)
    {
        using (response)
        {
            response.StatusCode.Should().Be(HttpStatusCode.NotFound);
            response.Content.Headers.ContentType!.MediaType.Should().Be("application/problem+json");
            if (checkCode)
            {
                using var json = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
                json.RootElement.GetProperty("errors")
                    .EnumerateArray()
                    .Select(e => e.GetProperty("code").GetString())
                    .Should().Contain("itinerary.not_found");
            }
        }
    }
}
