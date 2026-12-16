using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TouristItineraries.Domain.Itineraries;

namespace TouristItineraries.Infrastructure.Persistence.Configurations;

public sealed class ParticipationChangeConfiguration : IEntityTypeConfiguration<ParticipationChange>
{
    public void Configure(EntityTypeBuilder<ParticipationChange> builder)
    {
        builder.ToTable("itinerary_participation_changes");
        builder.HasKey(change => change.Id);
        builder.Property(change => change.Id).HasColumnName("id").ValueGeneratedNever();
        builder.Property(change => change.ItineraryId).HasColumnName("itinerary_id");
        builder.Property(change => change.EditorId).HasColumnName("editor_id")
            .HasMaxLength(Itinerary.EditorIdMaxLength).IsRequired();
        builder.Property(change => change.PreviousStatus).HasColumnName("previous_status")
            .HasConversion<string>().HasMaxLength(32);
        builder.Property(change => change.NewStatus).HasColumnName("new_status")
            .HasConversion<string>().HasMaxLength(32);
        builder.Property(change => change.ChangedAtUtc).HasColumnName("changed_at_utc");
        builder.HasIndex(change => new { change.ItineraryId, change.ChangedAtUtc });
    }
}
