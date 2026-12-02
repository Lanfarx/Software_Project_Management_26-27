using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TouristItineraries.Domain.Itineraries;

namespace TouristItineraries.Infrastructure.Persistence.Configurations;

public sealed class FixedStopConfiguration : IEntityTypeConfiguration<FixedStop>
{
    internal const string PositionIndex = "ix_fixed_stops_itinerary_id_position";

    public void Configure(EntityTypeBuilder<FixedStop> builder)
    {
        builder.ToTable("fixed_stops", table =>
        {
            table.HasCheckConstraint("ck_fixed_stops_latitude", "latitude BETWEEN -90 AND 90");
            table.HasCheckConstraint("ck_fixed_stops_longitude", "longitude BETWEEN -180 AND 180");
            table.HasCheckConstraint("ck_fixed_stops_position", "position > 0");
        });
        builder.HasKey(stop => stop.Id);
        builder.Property(stop => stop.Id).HasColumnName("id").ValueGeneratedNever();
        builder.Property(stop => stop.ItineraryId).HasColumnName("itinerary_id");
        builder.Property(stop => stop.Position).HasColumnName("position");
        builder.Property(stop => stop.Name).HasColumnName("name").HasMaxLength(FixedStop.NameMaxLength).IsRequired();
        builder.Property(stop => stop.Description).HasColumnName("description").HasMaxLength(FixedStop.DescriptionMaxLength).IsRequired();
        builder.ComplexProperty(stop => stop.Coordinates, coordinates =>
        {
            coordinates.IsRequired();
            coordinates.Property(value => value.Latitude).HasColumnName("latitude");
            coordinates.Property(value => value.Longitude).HasColumnName("longitude");
        });
        builder.HasIndex(stop => new { stop.ItineraryId, stop.Position })
            .IsUnique()
            .HasDatabaseName(PositionIndex);
    }
}
