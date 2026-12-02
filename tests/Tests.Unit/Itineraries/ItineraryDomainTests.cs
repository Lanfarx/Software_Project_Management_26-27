using FluentAssertions;
using TouristItineraries.Domain.Common;
using TouristItineraries.Domain.Itineraries;
using Xunit;

namespace TouristItineraries.Tests.Unit.Itineraries;

public sealed class ItineraryDomainTests
{
    private static readonly DateTimeOffset FixedNow = new(2026, 12, 2, 10, 0, 0, TimeSpan.Zero);

    [Fact]
    [Trait("Story", "US01")]
    [Trait("AC", "AC01")]
    public void US01_AC01_Create_WithValidRequiredFields_TrimsValuesAndSucceeds()
    {
        var result = Itinerary.Create(
            "editor-1",
            "  Medieval Abbeys  ",
            "  Heritage  ",
            "  A route through historic abbeys.  ",
            "  Marche  ",
            null,
            null,
            FixedNow);

        result.IsSuccess.Should().BeTrue();
        result.Value.Title.Should().Be("Medieval Abbeys");
        result.Value.Theme.Should().Be("Heritage");
        result.Value.Description.Should().Be("A route through historic abbeys.");
        result.Value.GeographicArea.Should().Be("Marche");
        result.Value.TravelMode.Should().BeNull();
        result.Value.EstimatedDuration.Should().BeNull();
        result.Value.CreatedAtUtc.Should().Be(FixedNow);
        result.Value.UpdatedAtUtc.Should().Be(FixedNow);
    }

    [Fact]
    [Trait("Story", "US01")]
    [Trait("AC", "AC01")]
    public void US01_AC01_Create_WithValidOptionalFields_PreservesTrimmedOptionalFields()
    {
        var result = Itinerary.Create(
            "editor-1",
            "Coastal Villages",
            "Nature",
            "Scenic coastal trail.",
            "Conero",
            "  Walking  ",
            "  3 hours  ",
            FixedNow);

        result.IsSuccess.Should().BeTrue();
        result.Value.TravelMode.Should().Be("Walking");
        result.Value.EstimatedDuration.Should().Be("3 hours");
    }

    [Fact]
    [Trait("Story", "US01")]
    [Trait("AC", "AC02")]
    public void US01_AC02_Create_DefaultsToDraftAndClosedParticipation()
    {
        var result = Itinerary.Create(
            "editor-1",
            "Hilltop Towns",
            "Culture",
            "Historic hilltop route.",
            "Umbria",
            null,
            null,
            FixedNow);

        result.IsSuccess.Should().BeTrue();
        result.Value.Status.Should().Be(ItineraryStatus.Draft);
        result.Value.ParticipationStatus.Should().Be(ParticipationStatus.Closed);
    }

    [Fact]
    [Trait("Story", "US01")]
    [Trait("AC", "AC03")]
    public void US01_AC03_Create_AssignsDistinctUniqueIdsAndResponsibleEditor()
    {
        var first = Itinerary.Create("editor-1", "Route A", "Art", "Desc A", "Area A", null, null, FixedNow);
        var second = Itinerary.Create("editor-2", "Route A", "Art", "Desc A", "Area A", null, null, FixedNow);

        first.IsSuccess.Should().BeTrue();
        second.IsSuccess.Should().BeTrue();
        first.Value.Id.Should().NotBeEmpty();
        second.Value.Id.Should().NotBeEmpty();
        first.Value.Id.Should().NotBe(second.Value.Id);
        first.Value.ResponsibleEditorId.Should().Be("editor-1");
        second.Value.ResponsibleEditorId.Should().Be("editor-2");
    }

    [Fact]
    [Trait("Story", "US01")]
    [Trait("AC", "AC04")]
    public void US01_AC04_Create_WithMissingAndWhitespaceMandatoryFields_ReturnsAllValidationErrors()
    {
        var result = Itinerary.Create(
            "editor-1",
            null,
            "   ",
            "",
            "\t",
            null,
            null,
            FixedNow);

        result.IsFailure.Should().BeTrue();
        result.Errors.Should().HaveCount(4);
        result.Errors.Should().OnlyContain(e => e.Type == ErrorType.Validation);
        result.Errors.Select(e => e.Code).Should().BeEquivalentTo([
            "itinerary.title.required",
            "itinerary.theme.required",
            "itinerary.description.required",
            "itinerary.geographicArea.required"
        ]);
    }

    [Fact]
    [Trait("Story", "US01")]
    [Trait("AC", "AC04")]
    public void US01_AC04_Create_WithOverLengthAndBlankOptionalFields_ReturnsValidationErrors()
    {
        var result = Itinerary.Create(
            "editor-1",
            new string('T', Itinerary.TitleMaxLength + 1),
            new string('H', Itinerary.ThemeMaxLength + 1),
            new string('D', Itinerary.DescriptionMaxLength + 1),
            new string('G', Itinerary.GeographicAreaMaxLength + 1),
            "   ",
            new string('E', Itinerary.EstimatedDurationMaxLength + 1),
            FixedNow);

        result.IsFailure.Should().BeTrue();
        result.Errors.Select(e => e.Code).Should().BeEquivalentTo([
            "itinerary.title.too_long",
            "itinerary.theme.too_long",
            "itinerary.description.too_long",
            "itinerary.geographicArea.too_long",
            "itinerary.travelMode.invalid",
            "itinerary.estimatedDuration.too_long"
        ]);
    }

    [Fact]
    [Trait("Story", "US01")]
    [Trait("AC", "AC05")]
    public void US01_AC05_EnsureOwnedBy_ReturnsSuccessForCreatorAndForbiddenForOtherEditor()
    {
        var itinerary = Itinerary.Create(
            "editor-1",
            "Wine Trail",
            "Gastronomy",
            "Local vineyards.",
            "Tuscany",
            null,
            null,
            FixedNow).Value;

        itinerary.EnsureOwnedBy("editor-1").IsSuccess.Should().BeTrue();

        var otherEditorResult = itinerary.EnsureOwnedBy("editor-2");
        otherEditorResult.IsFailure.Should().BeTrue();
        otherEditorResult.Errors.Should().ContainSingle(e => e.Type == ErrorType.Forbidden);
    }
}
