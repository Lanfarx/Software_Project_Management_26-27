using FluentAssertions;
using TouristItineraries.Application.Itineraries;
using TouristItineraries.Domain.Itineraries;
using Xunit;

namespace TouristItineraries.Tests.Unit.Itineraries;

[Trait("Story", "US06")]
public sealed class ParticipationStatusTests
{
    private static readonly DateTimeOffset PublishedAt = new(2026, 12, 16, 10, 0, 0, TimeSpan.Zero);

    [Fact]
    [Trait("AC", "AC01")]
    public void US06_AC01_DraftCannotOpenParticipation_LeavesItineraryUnchanged()
    {
        var draft = CreateDraft();

        var result = draft.SetParticipationStatus(ParticipationStatus.Open, PublishedAt.AddMinutes(1));

        result.Errors.Should().ContainSingle().Which.Code.Should().Be("itinerary.not_published");
        draft.ParticipationStatus.Should().Be(ParticipationStatus.Closed);
        draft.UpdatedAtUtc.Should().Be(PublishedAt);
    }

    [Fact]
    [Trait("AC", "AC04")]
    public void US06_AC04_OpenAndCloseParticipation_PreservesPublication()
    {
        var itinerary = CreatePublished();

        itinerary.SetParticipationStatus(ParticipationStatus.Open, PublishedAt.AddMinutes(1))
            .Value.Should().BeTrue();
        itinerary.ParticipationStatus.Should().Be(ParticipationStatus.Open);
        itinerary.SetParticipationStatus(ParticipationStatus.Closed, PublishedAt.AddMinutes(2))
            .Value.Should().BeTrue();

        itinerary.ParticipationStatus.Should().Be(ParticipationStatus.Closed);
        itinerary.Status.Should().Be(ItineraryStatus.Published);
        itinerary.PublishedAtUtc.Should().Be(PublishedAt);
    }

    [Fact]
    [Trait("AC", "AC06")]
    public async Task US06_AC06_RepeatedState_DoesNotSaveOrChangeTimestamp()
    {
        var itinerary = CreatePublished();
        var store = new FakeItineraryStore();
        store.Items.Add(itinerary);
        var now = PublishedAt.AddMinutes(1);
        var handler = new SetParticipationStatusHandler(
            store, new FakeCurrentUser("owner", "Editor"), new FixedTimeProvider(now));
        var request = new SetParticipationStatusRequest("Open");

        (await handler.HandleAsync(itinerary.Id, request, default)).IsSuccess.Should().BeTrue();
        (await handler.HandleAsync(itinerary.Id, request, default)).IsSuccess.Should().BeTrue();

        store.SaveCalls.Should().Be(1);
        itinerary.UpdatedAtUtc.Should().Be(now);
    }

    private static Itinerary CreateDraft() =>
        Itinerary.Create("owner", "Heritage route", "Heritage", "Walking route", "Marche", null, null, PublishedAt).Value;

    private static Itinerary CreatePublished()
    {
        var itinerary = CreateDraft();
        itinerary.AddStop("Abbey", "Main entrance", 43, 13, PublishedAt).IsSuccess.Should().BeTrue();
        itinerary.AddStop("Museum", "South door", 44, 13, PublishedAt).IsSuccess.Should().BeTrue();
        itinerary.Publish(PublishedAt).IsSuccess.Should().BeTrue();
        return itinerary;
    }
}
