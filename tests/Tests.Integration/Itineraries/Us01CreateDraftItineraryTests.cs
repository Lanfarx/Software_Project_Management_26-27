using System.Net;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using FluentAssertions;
using TouristItineraries.Application.Itineraries;
using TouristItineraries.Domain.Itineraries;
using TouristItineraries.Tests.Integration.Fixtures;
using Xunit;

namespace TouristItineraries.Tests.Integration.Itineraries;

[Collection("Postgres")]
public sealed class Us01CreateDraftItineraryTests(PostgresApiFixture fixture) : IAsyncLifetime
{
    public Task InitializeAsync() => fixture.ResetDatabaseAsync();

    public Task DisposeAsync() => Task.CompletedTask;

    [Fact]
    [Trait("Story", "US01")]
    [Trait("AC", "AC01")]
    public async Task US01_AC01_PostCreateItinerary_AsAuthenticatedEditor_Returns201WithLocationAndBody()
    {
        using var client = fixture.CreateClientWithHeaders("editor-1", "Editor");

        var response = await client.PostAsJsonAsync("/api/editor/itineraries", new
        {
            title = "Medieval Abbeys",
            theme = "Heritage",
            description = "Route connecting medieval abbeys.",
            geographicArea = "Marche"
        });

        response.StatusCode.Should().Be(HttpStatusCode.Created);
        var body = await response.Content.ReadFromJsonAsync<ItineraryResponse>();
        body.Should().NotBeNull();
        body!.Id.Should().NotBeEmpty();
        body.Title.Should().Be("Medieval Abbeys");
        body.Theme.Should().Be("Heritage");
        body.Description.Should().Be("Route connecting medieval abbeys.");
        body.GeographicArea.Should().Be("Marche");
        body.TravelMode.Should().BeNull();
        body.EstimatedDuration.Should().BeNull();
        response.Headers.Location.Should().NotBeNull();
        response.Headers.Location!.ToString().Should().Be($"/api/editor/itineraries/{body.Id}");
    }

    [Fact]
    [Trait("Story", "US01")]
    [Trait("AC", "AC01")]
    public async Task US01_AC01_PostCreateItinerary_WithOptionalFields_PersistsAndReturnsThem()
    {
        using var client = fixture.CreateClientWithHeaders("editor-1", "Editor");

        var response = await client.PostAsJsonAsync("/api/editor/itineraries", new
        {
            title = "Coastal Walk",
            theme = "Nature",
            description = "Trail along the cliffs.",
            geographicArea = "Conero",
            travelMode = "Walking",
            estimatedDuration = "3 hours"
        });

        response.StatusCode.Should().Be(HttpStatusCode.Created);
        var created = await response.Content.ReadFromJsonAsync<ItineraryResponse>();
        created.Should().NotBeNull();
        created!.TravelMode.Should().Be("Walking");
        created.EstimatedDuration.Should().Be("3 hours");

        var reopened = await client.GetFromJsonAsync<ItineraryResponse>($"/api/editor/itineraries/{created.Id}");
        reopened.Should().NotBeNull();
        reopened!.TravelMode.Should().Be("Walking");
        reopened.EstimatedDuration.Should().Be("3 hours");
    }

    [Fact]
    [Trait("Story", "US01")]
    [Trait("AC", "AC01")]
    public async Task US01_AC01_PostCreateItinerary_WithCaseInsensitiveTrimmedRole_Returns201()
    {
        using var client = fixture.CreateClientWithHeaders("  editor-1  ", "  edITor  ");

        var response = await client.PostAsJsonAsync("/api/editor/itineraries", ValidPayload());

        response.StatusCode.Should().Be(HttpStatusCode.Created);
        var body = await response.Content.ReadFromJsonAsync<ItineraryResponse>();
        body!.ResponsibleEditorId.Should().Be("editor-1");
    }

    [Fact]
    [Trait("Story", "US01")]
    [Trait("AC", "AC01")]
    public async Task US01_AC01_PostCreateItinerary_WithDuplicateTitle_SucceedsWithDistinctIds()
    {
        using var client = fixture.CreateClientWithHeaders("editor-1", "Editor");

        var first = await client.PostAsJsonAsync("/api/editor/itineraries", ValidPayload());
        var second = await client.PostAsJsonAsync("/api/editor/itineraries", ValidPayload());

        first.StatusCode.Should().Be(HttpStatusCode.Created);
        second.StatusCode.Should().Be(HttpStatusCode.Created);

        var firstBody = await first.Content.ReadFromJsonAsync<ItineraryResponse>();
        var secondBody = await second.Content.ReadFromJsonAsync<ItineraryResponse>();
        firstBody!.Id.Should().NotBe(secondBody!.Id);
    }

    [Fact]
    [Trait("Story", "US01")]
    [Trait("AC", "AC01")]
    public async Task US01_AC01_PostCreateItinerary_WithoutAuthHeaders_Returns401ProblemDetails()
    {
        using var client = fixture.CreateClient();

        var response = await client.PostAsJsonAsync("/api/editor/itineraries", ValidPayload());

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        response.Content.Headers.ContentType?.MediaType.Should().Be("application/problem+json");
        (await fixture.CountItinerariesAsync()).Should().Be(0);
    }

    [Fact]
    [Trait("Story", "US01")]
    [Trait("AC", "AC01")]
    public async Task US01_AC01_PostCreateItinerary_WithNonEditorRole_Returns403ProblemDetails()
    {
        using var client = fixture.CreateClientWithHeaders("operator-1", "Operator");

        var response = await client.PostAsJsonAsync("/api/editor/itineraries", ValidPayload());

        response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
        response.Content.Headers.ContentType?.MediaType.Should().Be("application/problem+json");
        (await fixture.CountItinerariesAsync()).Should().Be(0);
    }

    [Fact]
    [Trait("Story", "US01")]
    [Trait("AC", "AC02")]
    public async Task US01_AC02_CreatedItinerary_HasDraftStatusAndDoesNotAppearInPublicCatalog()
    {
        using var editorClient = fixture.CreateClientWithHeaders("editor-1", "Editor");
        var createResponse = await editorClient.PostAsJsonAsync("/api/editor/itineraries", ValidPayload());
        createResponse.StatusCode.Should().Be(HttpStatusCode.Created);
        var created = await createResponse.Content.ReadFromJsonAsync<ItineraryResponse>();

        created!.Status.Should().Be("Draft");
        created.ParticipationStatus.Should().Be("Closed");

        using var publicClient = fixture.CreateClient();
        var catalogResponse = await publicClient.GetAsync("/api/itineraries");
        catalogResponse.StatusCode.Should().Be(HttpStatusCode.OK);
        var catalog = await catalogResponse.Content.ReadFromJsonAsync<PublicCatalogResponse>();
        catalog.Should().NotBeNull();
        catalog!.Items.Should().BeEmpty();
        catalog.Message.Should().NotBeNullOrWhiteSpace();
    }

    [Fact]
    [Trait("Story", "US01")]
    [Trait("AC", "AC02")]
    public async Task US01_AC02_PostCreateItinerary_AttemptMassAssignmentStatusPublished_RemainsDraft()
    {
        using var client = fixture.CreateClientWithHeaders("editor-1", "Editor");

        var response = await client.PostAsJsonAsync("/api/editor/itineraries", new
        {
            title = "Attempted Publish",
            theme = "History",
            description = "Trying to bypass draft status.",
            geographicArea = "Lazio",
            status = "Published",
            participationStatus = "Open"
        });

        response.StatusCode.Should().Be(HttpStatusCode.Created);
        var body = await response.Content.ReadFromJsonAsync<ItineraryResponse>();
        body!.Status.Should().Be("Draft");
        body.ParticipationStatus.Should().Be("Closed");
    }

    [Fact]
    [Trait("Story", "US01")]
    [Trait("AC", "AC03")]
    public async Task US01_AC03_PostCreateTwoItineraries_AssignsDistinctIdsAndRecordsEditorHeader()
    {
        using var editor1 = fixture.CreateClientWithHeaders("editor-1", "Editor");
        using var editor2 = fixture.CreateClientWithHeaders("editor-2", "Editor");

        var firstResponse = await editor1.PostAsJsonAsync("/api/editor/itineraries", ValidPayload("Route One"));
        var secondResponse = await editor2.PostAsJsonAsync("/api/editor/itineraries", ValidPayload("Route Two"));

        var first = await firstResponse.Content.ReadFromJsonAsync<ItineraryResponse>();
        var second = await secondResponse.Content.ReadFromJsonAsync<ItineraryResponse>();

        first!.Id.Should().NotBeEmpty();
        second!.Id.Should().NotBeEmpty();
        first.Id.Should().NotBe(second.Id);
        first.ResponsibleEditorId.Should().Be("editor-1");
        second.ResponsibleEditorId.Should().Be("editor-2");
    }

    [Fact]
    [Trait("Story", "US01")]
    [Trait("AC", "AC03")]
    public async Task US01_AC03_PostCreateItinerary_AttemptMassAssignmentIdAndEditor_IgnoresClientValues()
    {
        var forgedId = Guid.Parse("11111111-1111-1111-1111-111111111111");
        using var client = fixture.CreateClientWithHeaders("real-editor", "Editor");

        var response = await client.PostAsJsonAsync("/api/editor/itineraries", new
        {
            id = forgedId,
            responsibleEditorId = "forged-editor",
            title = "Legit Route",
            theme = "Art",
            description = "Description.",
            geographicArea = "Veneto"
        });

        response.StatusCode.Should().Be(HttpStatusCode.Created);
        var body = await response.Content.ReadFromJsonAsync<ItineraryResponse>();
        body!.Id.Should().NotBe(forgedId);
        body.ResponsibleEditorId.Should().Be("real-editor");
    }

    [Fact]
    [Trait("Story", "US01")]
    [Trait("AC", "AC04")]
    public async Task US01_AC04_PostCreateItinerary_WithMissingMandatoryFields_Returns400ProblemDetailsAndPersistsNothing()
    {
        using var client = fixture.CreateClientWithHeaders("editor-1", "Editor");

        var response = await client.PostAsJsonAsync("/api/editor/itineraries", new { });

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        response.Content.Headers.ContentType?.MediaType.Should().Be("application/problem+json");
        var json = await response.Content.ReadFromJsonAsync<JsonElement>();
        json.GetProperty("errors").GetArrayLength().Should().Be(4);
        (await fixture.CountItinerariesAsync()).Should().Be(0);
    }

    [Fact]
    [Trait("Story", "US01")]
    [Trait("AC", "AC04")]
    public async Task US01_AC04_PostCreateItinerary_WithWhitespaceMandatoryFields_Returns400AndPersistsNothing()
    {
        using var client = fixture.CreateClientWithHeaders("editor-1", "Editor");

        var response = await client.PostAsJsonAsync("/api/editor/itineraries", new
        {
            title = "   ",
            theme = "\t",
            description = " ",
            geographicArea = ""
        });

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        response.Content.Headers.ContentType?.MediaType.Should().Be("application/problem+json");
        (await fixture.CountItinerariesAsync()).Should().Be(0);
    }

    [Fact]
    [Trait("Story", "US01")]
    [Trait("AC", "AC04")]
    public async Task US01_AC04_PostCreateItinerary_WithTooLongField_Returns400AndPersistsNothing()
    {
        using var client = fixture.CreateClientWithHeaders("editor-1", "Editor");

        var response = await client.PostAsJsonAsync("/api/editor/itineraries", new
        {
            title = new string('A', Itinerary.TitleMaxLength + 1),
            theme = "Heritage",
            description = "Valid description.",
            geographicArea = "Marche"
        });

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        response.Content.Headers.ContentType?.MediaType.Should().Be("application/problem+json");
        (await fixture.CountItinerariesAsync()).Should().Be(0);
    }

    [Fact]
    [Trait("Story", "US01")]
    [Trait("AC", "AC04")]
    public async Task US01_AC04_PostCreateItinerary_WithMalformedJson_Returns400ProblemDetailsAndPersistsNothing()
    {
        using var client = fixture.CreateClientWithHeaders("editor-1", "Editor");
        using var content = new StringContent("{ \"title\": ", Encoding.UTF8, "application/json");

        var response = await client.PostAsync("/api/editor/itineraries", content);

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        response.Content.Headers.ContentType?.MediaType.Should().Be("application/problem+json");
        (await fixture.CountItinerariesAsync()).Should().Be(0);
    }

    [Fact]
    [Trait("Story", "US01")]
    [Trait("AC", "AC05")]
    public async Task US01_AC05_GetDraftItinerary_ByCreatorEditor_ReturnsPreviouslySavedData()
    {
        using var client = fixture.CreateClientWithHeaders("editor-1", "Editor");
        var createResponse = await client.PostAsJsonAsync("/api/editor/itineraries", new
        {
            title = "Renaissance Palaces",
            theme = "Architecture",
            description = "Historic urban route.",
            geographicArea = "Urbino",
            travelMode = "Walking",
            estimatedDuration = "2 hours"
        });
        var created = await createResponse.Content.ReadFromJsonAsync<ItineraryResponse>();

        var reopenResponse = await client.GetAsync($"/api/editor/itineraries/{created!.Id}");

        reopenResponse.StatusCode.Should().Be(HttpStatusCode.OK);
        var reopened = await reopenResponse.Content.ReadFromJsonAsync<ItineraryResponse>();
        reopened.Should().BeEquivalentTo(created, options => options
            .Using<DateTimeOffset>(ctx => ctx.Subject.Should().BeCloseTo(ctx.Expectation, TimeSpan.FromMilliseconds(1)))
            .WhenTypeIs<DateTimeOffset>());
    }

    [Fact]
    [Trait("Story", "US01")]
    [Trait("AC", "AC05")]
    public async Task US01_AC05_GetDraftItinerary_ByDifferentEditor_Returns403ProblemDetails()
    {
        using var creatorClient = fixture.CreateClientWithHeaders("editor-1", "Editor");
        var createResponse = await creatorClient.PostAsJsonAsync("/api/editor/itineraries", ValidPayload());
        var created = await createResponse.Content.ReadFromJsonAsync<ItineraryResponse>();

        using var otherClient = fixture.CreateClientWithHeaders("editor-2", "Editor");
        var reopenResponse = await otherClient.GetAsync($"/api/editor/itineraries/{created!.Id}");

        reopenResponse.StatusCode.Should().Be(HttpStatusCode.Forbidden);
        reopenResponse.Content.Headers.ContentType?.MediaType.Should().Be("application/problem+json");
    }

    [Fact]
    [Trait("Story", "US01")]
    [Trait("AC", "AC05")]
    public async Task US01_AC05_GetDraftItinerary_WithoutAuthHeaders_Returns401ProblemDetails()
    {
        using var creatorClient = fixture.CreateClientWithHeaders("editor-1", "Editor");
        var createResponse = await creatorClient.PostAsJsonAsync("/api/editor/itineraries", ValidPayload());
        var created = await createResponse.Content.ReadFromJsonAsync<ItineraryResponse>();

        using var anonymousClient = fixture.CreateClient();
        var reopenResponse = await anonymousClient.GetAsync($"/api/editor/itineraries/{created!.Id}");

        reopenResponse.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        reopenResponse.Content.Headers.ContentType?.MediaType.Should().Be("application/problem+json");
    }

    [Fact]
    [Trait("Story", "US01")]
    [Trait("AC", "AC05")]
    public async Task US01_AC05_GetDraftItinerary_WithUnknownId_Returns404ProblemDetails()
    {
        using var client = fixture.CreateClientWithHeaders("editor-1", "Editor");

        var response = await client.GetAsync($"/api/editor/itineraries/{Guid.NewGuid()}");

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
        response.Content.Headers.ContentType?.MediaType.Should().Be("application/problem+json");
    }

    private static object ValidPayload(string title = "Medieval Abbeys") => new
    {
        title,
        theme = "Heritage",
        description = "Route connecting medieval abbeys.",
        geographicArea = "Marche"
    };
}
