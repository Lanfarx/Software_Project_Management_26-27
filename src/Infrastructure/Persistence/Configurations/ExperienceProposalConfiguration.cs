using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TouristItineraries.Domain.Experiences;
using TouristItineraries.Domain.Itineraries;

namespace TouristItineraries.Infrastructure.Persistence.Configurations;

public sealed class ExperienceProposalConfiguration : IEntityTypeConfiguration<ExperienceProposal>
{
    public void Configure(EntityTypeBuilder<ExperienceProposal> builder)
    {
        builder.ToTable("experience_proposals", table =>
        {
            table.HasCheckConstraint(
                "ck_experience_proposals_copy_metadata",
                "source_proposal_id IS NULL OR copied_at_utc IS NOT NULL");
        });
        builder.HasKey(proposal => proposal.Id);
        builder.Property(proposal => proposal.Id).HasColumnName("id").ValueGeneratedNever();
        builder.Property(proposal => proposal.ItineraryId).HasColumnName("itinerary_id");
        builder.Property(proposal => proposal.FromStopId).HasColumnName("from_stop_id");
        builder.Property(proposal => proposal.ToStopId).HasColumnName("to_stop_id");
        builder.Property(proposal => proposal.OperatorId).HasColumnName("operator_id")
            .HasMaxLength(ExperienceProposal.OperatorIdMaxLength).IsRequired();
        builder.Property(proposal => proposal.Title).HasColumnName("title")
            .HasMaxLength(ExperienceProposal.TitleMaxLength).IsRequired();
        builder.Property(proposal => proposal.Description).HasColumnName("description")
            .HasMaxLength(ExperienceProposal.DescriptionMaxLength).IsRequired();
        builder.Property(proposal => proposal.LocationLabel).HasColumnName("location_label")
            .HasMaxLength(ExperienceProposal.LocationLabelMaxLength);
        builder.ComplexProperty(proposal => proposal.Coordinates, coordinates =>
        {
            coordinates.IsRequired();
            coordinates.Property(value => value.Latitude).HasColumnName("latitude");
            coordinates.Property(value => value.Longitude).HasColumnName("longitude");
        });
        builder.Property(proposal => proposal.Pricing).HasColumnName("pricing").HasConversion<string>().HasMaxLength(16);
        builder.Property(proposal => proposal.PriceEur).HasColumnName("price_eur");
        builder.Property(proposal => proposal.DurationMinutes).HasColumnName("duration_minutes");
        builder.Property(proposal => proposal.Status).HasColumnName("status").HasConversion<string>().HasMaxLength(32);
        builder.Property(proposal => proposal.SourceProposalId).HasColumnName("source_proposal_id");
        builder.Property(proposal => proposal.CopiedAtUtc).HasColumnName("copied_at_utc");
        builder.Property(proposal => proposal.CreatedAtUtc).HasColumnName("created_at_utc");
        builder.Property(proposal => proposal.UpdatedAtUtc).HasColumnName("updated_at_utc");
        builder.Property<uint>("xmin").IsRowVersion();
        builder.HasOne<Itinerary>().WithMany().HasForeignKey(proposal => proposal.ItineraryId);
        builder.HasOne<FixedStop>().WithMany().HasForeignKey(proposal => proposal.FromStopId).OnDelete(DeleteBehavior.NoAction);
        builder.HasOne<FixedStop>().WithMany().HasForeignKey(proposal => proposal.ToStopId).OnDelete(DeleteBehavior.NoAction);
        builder.HasOne<ExperienceProposal>().WithMany().HasForeignKey(proposal => proposal.SourceProposalId)
            .OnDelete(DeleteBehavior.SetNull);
        builder.HasIndex(proposal => new { proposal.ItineraryId, proposal.Status });
        builder.HasIndex(proposal => proposal.SourceProposalId);

        builder.OwnsMany(proposal => proposal.Schedule, slots =>
        {
            slots.ToTable("experience_proposal_time_slots");
            slots.WithOwner().HasForeignKey("ProposalId");
            slots.Property<Guid>("ProposalId").HasColumnName("proposal_id");
            slots.Property(slot => slot.Day).HasColumnName("day").HasConversion<string>().HasMaxLength(9);
            slots.Property(slot => slot.StartsAt).HasColumnName("starts_at_ticks")
                .HasConversion(time => time.Ticks, ticks => new TimeOnly(ticks));
            slots.Property(slot => slot.EndsAt).HasColumnName("ends_at_ticks")
                .HasConversion(time => time.Ticks, ticks => new TimeOnly(ticks));
            slots.HasKey("ProposalId", nameof(WeeklyTimeSlot.Day), nameof(WeeklyTimeSlot.StartsAt));
        });
        builder.Navigation(proposal => proposal.Schedule).UsePropertyAccessMode(PropertyAccessMode.Field);
    }
}
