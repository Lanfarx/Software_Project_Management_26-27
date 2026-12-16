using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TouristItineraries.Domain.Itineraries;

namespace TouristItineraries.Infrastructure.Persistence.Configurations;

public sealed class ItineraryConfiguration : IEntityTypeConfiguration<Itinerary>
{
    public void Configure(EntityTypeBuilder<Itinerary> builder)
    {
        builder.ToTable("itineraries");

        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id)
            .HasColumnName("id")
            .ValueGeneratedNever();

        builder.Property(x => x.Title)
            .HasColumnName("title")
            .HasMaxLength(Itinerary.TitleMaxLength)
            .IsRequired();

        builder.Property(x => x.Theme)
            .HasColumnName("theme")
            .HasMaxLength(Itinerary.ThemeMaxLength)
            .IsRequired();

        builder.Property(x => x.Description)
            .HasColumnName("description")
            .HasMaxLength(Itinerary.DescriptionMaxLength)
            .IsRequired();

        builder.Property(x => x.GeographicArea)
            .HasColumnName("geographic_area")
            .HasMaxLength(Itinerary.GeographicAreaMaxLength)
            .IsRequired();

        builder.Property(x => x.TravelMode)
            .HasColumnName("travel_mode")
            .HasMaxLength(Itinerary.TravelModeMaxLength);

        builder.Property(x => x.EstimatedDuration)
            .HasColumnName("estimated_duration")
            .HasMaxLength(Itinerary.EstimatedDurationMaxLength);

        builder.Property(x => x.Status)
            .HasColumnName("status")
            .HasConversion<string>()
            .HasMaxLength(32)
            .IsRequired();

        builder.Property(x => x.ParticipationStatus)
            .HasColumnName("participation_status")
            .HasConversion<string>()
            .HasMaxLength(32)
            .IsRequired();

        builder.Property(x => x.ResponsibleEditorId)
            .HasColumnName("responsible_editor_id")
            .HasMaxLength(Itinerary.EditorIdMaxLength)
            .IsRequired();

        builder.Property(x => x.CreatedAtUtc)
            .HasColumnName("created_at_utc")
            .IsRequired();

        builder.Property(x => x.UpdatedAtUtc)
            .HasColumnName("updated_at_utc")
            .IsRequired();

        builder.Property(x => x.PublishedAtUtc)
            .HasColumnName("published_at_utc");

        builder.HasIndex(x => x.Status);
        builder.HasIndex(x => x.ResponsibleEditorId);

        builder.Property<uint>("xmin").IsRowVersion();
        builder.HasMany(x => x.Stops)
            .WithOne()
            .HasForeignKey(x => x.ItineraryId);
        builder.Navigation(x => x.Stops).UsePropertyAccessMode(PropertyAccessMode.Field);

        builder.HasMany<ParticipationChange>("_participationChanges")
            .WithOne()
            .HasForeignKey(change => change.ItineraryId);
    }
}
