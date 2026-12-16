using System.Net;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using TouristItineraries.Application.Itineraries;
using TouristItineraries.Domain.Itineraries;
using TouristItineraries.Infrastructure.Persistence;
using TouristItineraries.Tests.Integration.Fixtures;
using Xunit;

namespace TouristItineraries.Tests.Integration.Itineraries;

[Collection("Postgres")]
[Trait("Story", "US06")]
public sealed class Us06ParticipationStatusTests(PostgresApiFixture fixture) : IAsyncLifetime
{
    public Task InitializeAsync() => fixture.ResetDatabaseAsync();
    public Task DisposeAsync() => Task.CompletedTask;

    [Fact]
    [Trait("AC", "AC01")]
    public async Task US06_AC01_OwnerOpensPublishedItinerary_PersistsOpenState()
    {
        using var owner = fixture.CreateClientWithHeaders("owner", "Editor");
        var published = await CreatePublishedAsync(owner);

        var opened = await SetAsync(owner, published.Id, "Open");

        opened.ParticipationStatus.Should().Be("Open");
        (await ReadAsync(owner, published.Id)).ParticipationStatus.Should().Be("Open");
    }

    [Fact]
    [Trait("AC", "AC01")]
    public async Task US06_AC01_DraftOrMissingItinerary_RejectsOpening()
    {
        using var owner = fixture.CreateClientWithHeaders("owner", "Editor");
        var draft = await CreateDraftAsync(owner);
        var request = new SetParticipationStatusRequest("Open");
        using var attempt = await owner.PutAsJsonAsync(ParticipationPath(draft.Id), request);
        using var missing = await owner.PutAsJsonAsync(ParticipationPath(Guid.NewGuid()), request);

        await AssertProblemAsync(attempt, HttpStatusCode.Conflict, "itinerary.not_published");
        await AssertProblemAsync(missing, HttpStatusCode.NotFound, "itinerary.not_found");
        (await ReadAsync(owner, draft.Id)).ParticipationStatus.Should().Be("Closed");
        (await AuditAsync(draft.Id)).Should().BeEmpty();
    }

    [Theory]
    [InlineData("{}")]
    [InlineData("""{"participationStatus":null}""")]
    [InlineData("""{"participationStatus":""}""")]
    [InlineData("""{"participationStatus":"Published"}""")]
    [InlineData("""{"participationStatus":"1"}""")]
    [Trait("AC", "AC01")]
    public async Task US06_AC01_InvalidParticipationStatus_Returns400WithoutAudit(string json)
    {
        using var owner = fixture.CreateClientWithHeaders("owner", "Editor");
        var published = await CreatePublishedAsync(owner);
        using var body = new StringContent(json, Encoding.UTF8, "application/json");
        using var response = await owner.PutAsync(ParticipationPath(published.Id), body);

        await AssertProblemAsync(response, HttpStatusCode.BadRequest, "participation.status.invalid");
        (await ReadAsync(owner, published.Id)).ParticipationStatus.Should().Be("Closed");
        (await AuditAsync(published.Id)).Should().BeEmpty();
    }

    [Fact]
    [Trait("AC", "AC04")]
    public async Task US06_AC04_OpenAndClose_KeepsItineraryPublishedAndPublic()
    {
        using var owner = fixture.CreateClientWithHeaders("owner", "Editor");
        using var tourist = fixture.CreateClient();
        var published = await CreatePublishedAsync(owner);
        var storedPublicationTime = (await ReadAsync(owner, published.Id)).PublishedAtUtc;

        foreach (var target in new[] { "Open", "Closed" })
        {
            var changed = await SetAsync(owner, published.Id, target);
            changed.ParticipationStatus.Should().Be(target);
            changed.Status.Should().Be("Published");
            changed.PublishedAtUtc.Should().Be(storedPublicationTime);
            using var publicDetail = await tourist.GetAsync($"/api/itineraries/{published.Id}");
            publicDetail.StatusCode.Should().Be(HttpStatusCode.OK);
        }

        var persisted = await ReadAsync(owner, published.Id);
        persisted.Status.Should().Be("Published");
        persisted.ParticipationStatus.Should().Be("Closed");
    }

    [Theory]
    [InlineData(null, "Editor", HttpStatusCode.Unauthorized, "auth.unauthorized")]
    [InlineData("owner", null, HttpStatusCode.Unauthorized, "auth.unauthorized")]
    [InlineData("owner", "Operator", HttpStatusCode.Forbidden, "auth.forbidden")]
    [InlineData("another-editor", "Editor", HttpStatusCode.Forbidden, "itinerary.forbidden")]
    [Trait("AC", "AC05")]
    public async Task US06_AC05_UnauthorizedCaller_CannotOpenOrClose(
        string? editorId, string? role, HttpStatusCode status, string code)
    {
        using var owner = fixture.CreateClientWithHeaders("owner", "Editor");
        using var caller = fixture.CreateClientWithHeaders(editorId, role);
        var published = await CreatePublishedAsync(owner);

        using var open = await caller.PutAsJsonAsync(ParticipationPath(published.Id), new SetParticipationStatusRequest("Open"));
        await AssertProblemAsync(open, status, code);
        (await ReadAsync(owner, published.Id)).ParticipationStatus.Should().Be("Closed");

        await SetAsync(owner, published.Id, "Open");
        using var close = await caller.PutAsJsonAsync(ParticipationPath(published.Id), new SetParticipationStatusRequest("Closed"));
        await AssertProblemAsync(close, status, code);
        (await ReadAsync(owner, published.Id)).ParticipationStatus.Should().Be("Open");
        (await AuditAsync(published.Id)).Should().ContainSingle();
    }

    [Fact]
    [Trait("AC", "AC06")]
    public async Task US06_AC06_ActualTransitions_RecordEditorPreviousAndNewStateAndUtcTime()
    {
        using var owner = fixture.CreateClientWithHeaders("owner", "Editor");
        var published = await CreatePublishedAsync(owner);

        var opened = await SetAsync(owner, published.Id, "Open");
        var repeated = await SetAsync(owner, published.Id, "Open");
        var closed = await SetAsync(owner, published.Id, "Closed");
        var reopened = await SetAsync(owner, published.Id, "Open");

        repeated.UpdatedAtUtc.Should().BeCloseTo(opened.UpdatedAtUtc, TimeSpan.FromMicroseconds(1));
        var entries = await AuditAsync(published.Id);
        entries.Should().HaveCount(3).And.OnlyContain(change =>
            change.EditorId == "owner" && change.ChangedAtUtc.Offset == TimeSpan.Zero);
        entries.Select(change => (change.PreviousStatus, change.NewStatus)).Should().Equal(
            (ParticipationStatus.Closed, ParticipationStatus.Open),
            (ParticipationStatus.Open, ParticipationStatus.Closed),
            (ParticipationStatus.Closed, ParticipationStatus.Open));
        entries[0].ChangedAtUtc.Should().BeCloseTo(opened.UpdatedAtUtc, TimeSpan.FromMicroseconds(1));
        entries[1].ChangedAtUtc.Should().BeCloseTo(closed.UpdatedAtUtc, TimeSpan.FromMicroseconds(1));
        entries[2].ChangedAtUtc.Should().BeCloseTo(reopened.UpdatedAtUtc, TimeSpan.FromMicroseconds(1));
    }

    [Fact]
    [Trait("AC", "AC06")]
    public async Task US06_AC06_ConcurrentChanges_StaleWriteLeavesNoAuditEntry()
    {
        using var owner = fixture.CreateClientWithHeaders("owner", "Editor");
        var published = await CreatePublishedAsync(owner);
        using var scope = fixture.Services.CreateScope();
        var store = scope.ServiceProvider.GetRequiredService<IItineraryStore>();
        var stale = (await store.FindForUpdateAsync(published.Id, default))!;

        await SetAsync(owner, published.Id, "Open");
        stale.SetParticipationStatus(ParticipationStatus.Open, published.UpdatedAtUtc).Value.Should().BeTrue();

        var result = await store.SaveChangesAsync(stale, default);

        result.Errors.Should().ContainSingle().Which.Code.Should().Be("itinerary.concurrent_change");
        (await AuditAsync(published.Id)).Should().ContainSingle();
        (await ReadAsync(owner, published.Id)).ParticipationStatus.Should().Be("Open");
    }

    private async Task<ParticipationChange[]> AuditAsync(Guid id)
    {
        using var scope = fixture.Services.CreateScope();
        return await scope.ServiceProvider.GetRequiredService<AppDbContext>().Set<ParticipationChange>()
            .AsNoTracking().Where(change => change.ItineraryId == id)
            .OrderBy(change => change.ChangedAtUtc).ToArrayAsync();
    }

    private static async Task<ItineraryResponse> CreateDraftAsync(HttpClient client)
    {
        using var response = await client.PostAsJsonAsync("/api/editor/itineraries",
            new CreateItineraryRequest("Abbeys", "Heritage", "Walking route", "Marche"));
        response.StatusCode.Should().Be(HttpStatusCode.Created);
        return (await response.Content.ReadFromJsonAsync<ItineraryResponse>())!;
    }

    private static async Task<ItineraryResponse> CreatePublishedAsync(HttpClient client)
    {
        var draft = await CreateDraftAsync(client);
        var path = $"/api/editor/itineraries/{draft.Id}";
        using var first = await client.PostAsJsonAsync($"{path}/stops", new FixedStopRequest("Abbey", "Entrance", 43, 13));
        using var second = await client.PostAsJsonAsync($"{path}/stops", new FixedStopRequest("Museum", "South door", 44, 13));
        first.StatusCode.Should().Be(HttpStatusCode.Created);
        second.StatusCode.Should().Be(HttpStatusCode.Created);
        using var response = await client.PostAsync($"{path}/publish", null);
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        return (await response.Content.ReadFromJsonAsync<ItineraryResponse>())!;
    }

    private static async Task<ItineraryResponse> SetAsync(HttpClient client, Guid id, string status)
    {
        using var response = await client.PutAsJsonAsync(ParticipationPath(id), new SetParticipationStatusRequest(status));
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        return (await response.Content.ReadFromJsonAsync<ItineraryResponse>())!;
    }

    private static async Task<ItineraryResponse> ReadAsync(HttpClient client, Guid id) =>
        (await client.GetFromJsonAsync<ItineraryResponse>($"/api/editor/itineraries/{id}"))!;

    private static string ParticipationPath(Guid id) => $"/api/editor/itineraries/{id}/participation";

    private static async Task AssertProblemAsync(HttpResponseMessage response, HttpStatusCode status, string code)
    {
        response.StatusCode.Should().Be(status);
        response.Content.Headers.ContentType!.MediaType.Should().Be("application/problem+json");
        var problem = await response.Content.ReadFromJsonAsync<JsonElement>();
        problem.GetProperty("errors").EnumerateArray().Select(error => error.GetProperty("code").GetString())
            .Should().Contain(code);
    }
}
