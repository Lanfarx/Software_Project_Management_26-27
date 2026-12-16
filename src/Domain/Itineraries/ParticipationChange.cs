namespace TouristItineraries.Domain.Itineraries;

public sealed class ParticipationChange
{
    private ParticipationChange() { }

    internal ParticipationChange(
        Guid itineraryId, string editorId, ParticipationStatus previousStatus,
        ParticipationStatus newStatus, DateTimeOffset changedAtUtc)
    {
        Id = Guid.NewGuid();
        ItineraryId = itineraryId;
        EditorId = editorId;
        PreviousStatus = previousStatus;
        NewStatus = newStatus;
        ChangedAtUtc = changedAtUtc;
    }

    public Guid Id { get; private set; }
    public Guid ItineraryId { get; private set; }
    public string EditorId { get; private set; } = string.Empty;
    public ParticipationStatus PreviousStatus { get; private set; }
    public ParticipationStatus NewStatus { get; private set; }
    public DateTimeOffset ChangedAtUtc { get; private set; }
}
