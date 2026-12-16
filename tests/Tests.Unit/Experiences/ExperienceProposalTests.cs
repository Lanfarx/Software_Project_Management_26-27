using FluentAssertions;
using TouristItineraries.Domain.Experiences;
using TouristItineraries.Domain.Itineraries;
using Xunit;

namespace TouristItineraries.Tests.Unit.Experiences;

[Trait("Story", "US07")]
public sealed class ExperienceProposalTests
{
    private static readonly DateTimeOffset Now = new(2026, 12, 16, 10, 0, 0, TimeSpan.Zero);
    private static readonly ExperienceDetails Details = new(
        "Guided tour", "See the abbey", null, 43, 13, ExperiencePricing.Free, null, null, []);

    [Theory]
    [InlineData(ExperiencePricing.Free, null, 0)]
    [InlineData(ExperiencePricing.Free, 0, 0)]
    [InlineData(ExperiencePricing.Paid, 15, 15)]
    [Trait("AC", "AC03")]
    public void US07_AC03_ValidPricing_StoresCorrectCost(ExperiencePricing pricing, int? price, int expected)
    {
        var (itinerary, from, to) = PublishedOpen();

        var result = ExperienceProposal.Create(
            itinerary, from, to, "operator", Details with { Pricing = pricing, PriceEur = price }, Now);

        result.Value.PriceEur.Should().Be(expected);
    }

    [Fact]
    [Trait("AC", "AC05")]
    public void US07_AC05_AdjacentTimeSlots_AreAllowed()
    {
        var (itinerary, from, to) = PublishedOpen();
        WeeklyTimeSlot[] schedule =
        [
            new(DayOfWeek.Monday, new TimeOnly(10, 0), new TimeOnly(11, 0)),
            new(DayOfWeek.Monday, new TimeOnly(11, 0), new TimeOnly(12, 0)),
            new(DayOfWeek.Tuesday, new TimeOnly(10, 0), new TimeOnly(12, 0))
        ];

        var result = ExperienceProposal.Create(
            itinerary, from, to, "operator", Details with { Schedule = schedule, DurationMinutes = 60 }, Now);

        result.Value.Schedule.Should().Equal(schedule);
        result.Value.DurationMinutes.Should().Be(60);
    }

    [Fact]
    [Trait("AC", "AC07")]
    public void US07_AC07_InvalidFields_ReturnsEachRelevantFieldError()
    {
        var (itinerary, from, to) = PublishedOpen();
        var invalid = Details with { Title = " ", Description = null, Latitude = 91, Longitude = null, Pricing = null };

        var result = ExperienceProposal.Create(itinerary, from, to, "operator", invalid, Now);

        result.Errors.Select(error => error.Code).Should().BeEquivalentTo(
            "proposal.title.required", "proposal.description.required", "proposal.latitude.out_of_range",
            "proposal.longitude.required", "proposal.pricing.invalid");
    }

    private static (Itinerary Itinerary, Guid From, Guid To) PublishedOpen()
    {
        var itinerary = Itinerary.Create("editor", "Abbeys", "Heritage", "Walking route", "Marche", null, null, Now).Value;
        var from = itinerary.AddStop("First", "Entrance", 43, 13, Now).Value;
        var to = itinerary.AddStop("Second", "Exit", 44, 13, Now).Value;
        itinerary.Publish(Now).IsSuccess.Should().BeTrue();
        itinerary.SetParticipationStatus(ParticipationStatus.Open, Now).IsSuccess.Should().BeTrue();
        return (itinerary, from.Id, to.Id);
    }
}
