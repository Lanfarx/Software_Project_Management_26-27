using FluentAssertions;
using TouristItineraries.Domain.Itineraries;
using Xunit;

namespace TouristItineraries.Tests.Unit.Itineraries;

[Trait("Story", "US02")]
public sealed class FixedStopTests
{
    private static readonly DateTimeOffset Now = new(2026, 12, 2, 12, 0, 0, TimeSpan.Zero);

    [Fact]
    [Trait("AC", "AC01")]
    public void US02_AC01_AddStop_ValidFields_AppendsWithoutChangingExistingPositions()
    {
        var draft = CreateDraft();

        var first = draft.AddStop(" Abbey ", " Entrance ", 0, 0, Now).Value;
        var second = draft.AddStop("Square", "Fountain", 43, 13, Now).Value;

        first.Name.Should().Be("Abbey");
        first.Description.Should().Be("Entrance");
        first.ItineraryId.Should().Be(draft.Id);
        second.Id.Should().NotBe(first.Id);
        draft.Stops.Select(stop => stop.Position).Should().Equal(1, 2);
    }

    [Fact]
    [Trait("AC", "AC03")]
    public void US02_AC03_EditStop_ValidFields_PreservesIdentityAndUpdatesData()
    {
        var draft = CreateDraft();
        var original = draft.AddStop("Abbey", "Entrance", 0, 0, Now).Value;

        var updated = draft.EditStop(original.Id, "Museum", "South door", 45, 10, Now.AddMinutes(1)).Value;

        updated.Id.Should().Be(original.Id);
        updated.Position.Should().Be(1);
        updated.Name.Should().Be("Museum");
        updated.Description.Should().Be("South door");
        updated.Coordinates.Should().Be(Coordinates.Create(45, 10).Value);
        draft.UpdatedAtUtc.Should().Be(Now.AddMinutes(1));
    }

    [Theory]
    [InlineData(-90, -180)]
    [InlineData(0, 0)]
    [InlineData(90, 180)]
    [Trait("AC", "AC04")]
    public void US02_AC04_Coordinates_ExactBoundsAndZero_AreValid(double latitude, double longitude)
    {
        Coordinates.Create(latitude, longitude).IsSuccess.Should().BeTrue();
    }

    [Theory]
    [InlineData(90.000001, 0, "latitude")]
    [InlineData(-90.000001, 0, "latitude")]
    [InlineData(0, 180.000001, "longitude")]
    [InlineData(0, -180.000001, "longitude")]
    [InlineData(double.NaN, 0, "latitude")]
    [InlineData(0, double.PositiveInfinity, "longitude")]
    [InlineData(double.NegativeInfinity, 0, "latitude")]
    [Trait("AC", "AC04")]
    public void US02_AC04_InvalidCoordinates_AddAndEditFailWithoutMutation(double latitude, double longitude, string field)
    {
        var draft = CreateDraft();
        var original = draft.AddStop("Abbey", "Entrance", 0, 0, Now).Value;

        var add = draft.AddStop("Museum", "South door", latitude, longitude, Now.AddMinutes(1));
        var edit = draft.EditStop(original.Id, "Museum", "South door", latitude, longitude, Now.AddMinutes(1));

        add.Errors.Should().ContainSingle().Which.Code.Should().Be($"stop.{field}.out_of_range");
        edit.Errors.Should().ContainSingle().Which.Code.Should().Be($"stop.{field}.out_of_range");
        draft.Stops.Should().ContainSingle().Which.Name.Should().Be("Abbey");
        draft.UpdatedAtUtc.Should().Be(Now);
    }

    private static Itinerary CreateDraft() =>
        Itinerary.Create("editor", "Abbeys", "Heritage", "Walking route", "Marche", null, null, Now).Value;
}
