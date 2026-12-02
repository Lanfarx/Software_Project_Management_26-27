using System.Net;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using TouristItineraries.Application.Itineraries;
using TouristItineraries.Infrastructure.Persistence;
using TouristItineraries.Tests.Integration.Fixtures;
using Xunit;

namespace TouristItineraries.Tests.Integration.Itineraries;

[Collection("Postgres")]
[Trait("Story", "US02")]
public sealed class Us02FixedStopTests(PostgresApiFixture fixture)
{
    private static readonly FixedStopRequest Original = new("Abbey", "Main entrance", 43.123456789, 13.42);
    private static readonly FixedStopRequest Updated = new("Museum", "South door", -1.5, 0);

    [Fact]
    [Trait("AC", "AC01")]
    public async Task US02_AC01_PostValidStop_CreatesReadableResource()
    {
        using var owner = fixture.CreateClientWithHeaders("owner", "Editor");
        var path = await CreateDraftAsync(owner);

        using var response = await owner.PostAsJsonAsync($"{path}/stops", Original);

        response.StatusCode.Should().Be(HttpStatusCode.Created);
        var stop = (await response.Content.ReadFromJsonAsync<FixedStopResponse>())!;
        stop.Id.Should().NotBeEmpty();
        stop.Should().Be(new FixedStopResponse(stop.Id, Original.Name!, Original.Description!,
            Original.Latitude!.Value, Original.Longitude!.Value, 1));
        response.Headers.Location!.ToString().Should().Be($"{path}/stops/{stop.Id}");
        (await owner.GetFromJsonAsync<FixedStopResponse>(response.Headers.Location)).Should().Be(stop);
    }

    [Fact]
    [Trait("AC", "AC01")]
    public async Task US02_AC01_ConcurrentAppends_RejectsStaleWriteAndAllowsRetry()
    {
        using var owner = fixture.CreateClientWithHeaders("owner", "Editor");
        var path = await CreateDraftAsync(owner);
        var draft = await ReadDraftAsync(owner, path);
        using var firstScope = fixture.Services.CreateScope();
        using var staleScope = fixture.Services.CreateScope();
        var firstStore = firstScope.ServiceProvider.GetRequiredService<IItineraryStore>();
        var staleStore = staleScope.ServiceProvider.GetRequiredService<IItineraryStore>();
        var first = (await firstStore.FindForUpdateAsync(draft.Id, default))!;
        var stale = (await staleStore.FindForUpdateAsync(draft.Id, default))!;

        first.AddStop("Abbey", "Entrance", 43, 13, draft.UpdatedAtUtc).IsSuccess.Should().BeTrue();
        stale.AddStop("Museum", "South door", 44, 14, draft.UpdatedAtUtc).IsSuccess.Should().BeTrue();
        (await firstStore.SaveStopChangesAsync(first, default)).IsSuccess.Should().BeTrue();
        var collision = await staleStore.SaveStopChangesAsync(stale, default);

        collision.Errors.Should().ContainSingle().Which.Code.Should().Be("itinerary.concurrent_change");
        (await ReadDraftAsync(owner, path)).Stops.Should().ContainSingle().Which.Name.Should().Be("Abbey");
        (await AddStopAsync(owner, path, Updated)).Position.Should().Be(2);
    }

    [Theory]
    [InlineData("{}")]
    [InlineData("""{"name":" ","description":null,"latitude":43,"longitude":13}""")]
    [InlineData("""{"name":"Abbey","description":"Entry","latitude":null,"longitude":0}""")]
    [InlineData("""{"name":"Abbey","description":"Entry","latitude":0}""")]
    [InlineData("""{"name":"Abbey","description":"Entry","latitude":"invalid","longitude":13}""")]
    [Trait("AC", "AC01")]
    public async Task US02_AC01_MissingOrMalformedFields_Return400WithoutSaving(string body)
    {
        using var owner = fixture.CreateClientWithHeaders("owner", "Editor");
        var path = await CreateDraftAsync(owner);
        var original = await AddStopAsync(owner, path);

        using var createBody = new StringContent(body, Encoding.UTF8, "application/json");
        using var editBody = new StringContent(body, Encoding.UTF8, "application/json");
        using var add = await owner.PostAsync($"{path}/stops", createBody);
        using var edit = await owner.PutAsync($"{path}/stops/{original.Id}", editBody);

        await AssertProblemAsync(add, HttpStatusCode.BadRequest);
        await AssertProblemAsync(edit, HttpStatusCode.BadRequest);
        (await ReadDraftAsync(owner, path)).Stops.Should().Equal(original);
    }

    [Fact]
    [Trait("AC", "AC02")]
    public async Task US02_AC02_ReopenDraft_ReturnsOrderedStopsAndAdjacentMapSegments()
    {
        using var owner = fixture.CreateClientWithHeaders("owner", "Editor");
        var path = await CreateDraftAsync(owner);
        var first = await AddStopAsync(owner, path);
        (await ReadDraftAsync(owner, path)).Segments.Should().BeEmpty();
        var second = await AddStopAsync(owner, path, Updated);
        var third = await AddStopAsync(owner, path, new("Square", "Fountain", 43, 13));

        var draft = await ReadDraftAsync(owner, path);

        draft.Stops.Should().Equal(first, second, third);
        draft.Stops.Select(stop => stop.Position).Should().Equal(1, 2, 3);
        draft.Segments.Should().Equal(new RouteSegmentResponse(first.Id, second.Id),
            new RouteSegmentResponse(second.Id, third.Id));
    }

    [Fact]
    [Trait("AC", "AC03")]
    public async Task US02_AC03_PutExistingStop_PersistsFullEditAndKeepsPosition()
    {
        using var owner = fixture.CreateClientWithHeaders("owner", "Editor");
        var path = await CreateDraftAsync(owner);
        var first = await AddStopAsync(owner, path);
        var second = await AddStopAsync(owner, path);

        using var response = await owner.PutAsJsonAsync($"{path}/stops/{first.Id}", Updated);

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var edited = new FixedStopResponse(first.Id, "Museum", "South door", -1.5, 0, 1);
        (await response.Content.ReadFromJsonAsync<FixedStopResponse>()).Should().Be(edited);
        var draft = await ReadDraftAsync(owner, path);
        draft.Stops.Should().Equal(edited, second);
        draft.Segments.Should().Equal(new RouteSegmentResponse(first.Id, second.Id));
    }

    [Fact]
    [Trait("AC", "AC03")]
    public async Task US02_AC03_UnknownItineraryOrUnrelatedStop_Returns404()
    {
        using var owner = fixture.CreateClientWithHeaders("owner", "Editor");
        var path = await CreateDraftAsync(owner);
        var otherPath = await CreateDraftAsync(owner);
        var unrelatedStop = await AddStopAsync(owner, otherPath);
        var missingPath = $"/api/editor/itineraries/{Guid.NewGuid()}/stops";

        using var add = await owner.PostAsJsonAsync(missingPath, Original);
        using var editMissingItinerary = await owner.PutAsJsonAsync($"{missingPath}/{unrelatedStop.Id}", Updated);
        using var editMissingStop = await owner.PutAsJsonAsync($"{path}/stops/{Guid.NewGuid()}", Updated);
        using var editOther = await owner.PutAsJsonAsync($"{path}/stops/{unrelatedStop.Id}", Updated);

        await AssertProblemAsync(add, HttpStatusCode.NotFound, "itinerary.not_found");
        await AssertProblemAsync(editMissingItinerary, HttpStatusCode.NotFound, "itinerary.not_found");
        await AssertProblemAsync(editMissingStop, HttpStatusCode.NotFound, "stop.not_found");
        await AssertProblemAsync(editOther, HttpStatusCode.NotFound, "stop.not_found");
        (await ReadDraftAsync(owner, path)).Stops.Should().BeEmpty();
        (await ReadDraftAsync(owner, otherPath)).Stops.Should().Equal(unrelatedStop);
    }

    [Theory]
    [InlineData(-90, -180)]
    [InlineData(0, 0)]
    [InlineData(90, 180)]
    [Trait("AC", "AC04")]
    public async Task US02_AC04_CoordinatesAtBoundsOrZero_AreSavedOnBothWrites(double latitude, double longitude)
    {
        using var owner = fixture.CreateClientWithHeaders("owner", "Editor");
        var path = await CreateDraftAsync(owner);
        var original = await AddStopAsync(owner, path);
        var request = Updated with { Latitude = latitude, Longitude = longitude };

        var added = await AddStopAsync(owner, path, request);
        using var edit = await owner.PutAsJsonAsync($"{path}/stops/{original.Id}", request);

        edit.StatusCode.Should().Be(HttpStatusCode.OK);
        (await ReadDraftAsync(owner, path)).Stops.Should().Equal(
            new FixedStopResponse(original.Id, "Museum", "South door", latitude, longitude, 1),
            new FixedStopResponse(added.Id, "Museum", "South door", latitude, longitude, 2));
    }

    [Theory]
    [InlineData(90.000001, 0, "latitude")]
    [InlineData(-90.000001, 0, "latitude")]
    [InlineData(0, 180.000001, "longitude")]
    [InlineData(0, -180.000001, "longitude")]
    [Trait("AC", "AC04")]
    public async Task US02_AC04_CoordinatesOutsideBounds_BothWritesReturn400(
        double latitude, double longitude, string field)
    {
        using var owner = fixture.CreateClientWithHeaders("owner", "Editor");
        var path = await CreateDraftAsync(owner);
        var original = await AddStopAsync(owner, path);
        var invalid = Updated with { Latitude = latitude, Longitude = longitude };

        using var add = await owner.PostAsJsonAsync($"{path}/stops", invalid);
        using var edit = await owner.PutAsJsonAsync($"{path}/stops/{original.Id}", invalid);

        var code = $"stop.{field}.out_of_range";
        await AssertProblemAsync(add, HttpStatusCode.BadRequest, code);
        await AssertProblemAsync(edit, HttpStatusCode.BadRequest, code);
        (await ReadDraftAsync(owner, path)).Stops.Should().Equal(original);
    }

    [Theory]
    [InlineData(null, "Editor", HttpStatusCode.Unauthorized, "auth.unauthorized")]
    [InlineData("owner", null, HttpStatusCode.Unauthorized, "auth.unauthorized")]
    [InlineData("owner", "Tourist", HttpStatusCode.Forbidden, "auth.forbidden")]
    [InlineData("unknown-editor", "Editor", HttpStatusCode.Forbidden, "itinerary.forbidden")]
    [InlineData("other-editor", "Editor", HttpStatusCode.Forbidden, "itinerary.forbidden")]
    [Trait("AC", "AC05")]
    public async Task US02_AC05_UnauthorizedCaller_CannotCreateOrEdit(
        string? editor, string? role, HttpStatusCode status, string code)
    {
        using var owner = fixture.CreateClientWithHeaders("owner", "Editor");
        using var caller = fixture.CreateClientWithHeaders(editor, role);
        var path = await CreateDraftAsync(owner);
        var original = await AddStopAsync(owner, path);
        if (editor == "other-editor")
        {
            await CreateDraftAsync(caller);
        }

        using var add = await caller.PostAsJsonAsync($"{path}/stops", Updated);
        using var edit = await caller.PutAsJsonAsync($"{path}/stops/{original.Id}", Updated);

        await AssertProblemAsync(add, status, code);
        await AssertProblemAsync(edit, status, code);
        (await ReadDraftAsync(owner, path)).Stops.Should().Equal(original);
    }

    [Fact]
    [Trait("AC", "AC05")]
    public async Task US02_AC05_ResponsibleEditorCannotChangePublishedStops_Returns409()
    {
        using var owner = fixture.CreateClientWithHeaders("owner", "Editor");
        var path = await CreateDraftAsync(owner);
        var original = await AddStopAsync(owner, path);
        var draft = await ReadDraftAsync(owner, path);
        using (var scope = fixture.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            await db.Database.ExecuteSqlInterpolatedAsync(
                $"UPDATE itineraries SET status = 'Published' WHERE id = {draft.Id}");
        }

        using var add = await owner.PostAsJsonAsync($"{path}/stops", Updated);
        using var edit = await owner.PutAsJsonAsync($"{path}/stops/{original.Id}", Updated);

        await AssertProblemAsync(add, HttpStatusCode.Conflict, "itinerary.not_draft");
        await AssertProblemAsync(edit, HttpStatusCode.Conflict, "itinerary.not_draft");
        (await ReadDraftAsync(owner, path)).Stops.Should().Equal(original);
    }

    private static async Task<string> CreateDraftAsync(HttpClient client)
    {
        using var response = await client.PostAsJsonAsync("/api/editor/itineraries",
            new CreateItineraryRequest("Abbeys", "Heritage", "Walking route", "Marche"));
        response.StatusCode.Should().Be(HttpStatusCode.Created);
        return response.Headers.Location!.ToString();
    }

    private static async Task<FixedStopResponse> AddStopAsync(
        HttpClient client, string path, FixedStopRequest? request = null)
    {
        using var response = await client.PostAsJsonAsync($"{path}/stops", request ?? Original);
        response.StatusCode.Should().Be(HttpStatusCode.Created);
        return (await response.Content.ReadFromJsonAsync<FixedStopResponse>())!;
    }

    private static async Task<ItineraryResponse> ReadDraftAsync(HttpClient client, string path) =>
        (await client.GetFromJsonAsync<ItineraryResponse>(path))!;

    private static async Task AssertProblemAsync(HttpResponseMessage response, HttpStatusCode status, string? code = null)
    {
        response.StatusCode.Should().Be(status);
        response.Content.Headers.ContentType!.MediaType.Should().Be("application/problem+json");
        if (code is not null)
        {
            var problem = await response.Content.ReadFromJsonAsync<JsonElement>();
            problem.GetProperty("errors").EnumerateArray().Select(error => error.GetProperty("code").GetString())
                .Should().Contain(code);
        }
    }
}
