using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TouristItineraries.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddProposalCopyMetadata : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTimeOffset>(
                name: "copied_at_utc",
                table: "experience_proposals",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "source_proposal_id",
                table: "experience_proposals",
                type: "uuid",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_experience_proposals_source_proposal_id",
                table: "experience_proposals",
                column: "source_proposal_id");

            migrationBuilder.AddCheckConstraint(
                name: "ck_experience_proposals_copy_metadata",
                table: "experience_proposals",
                sql: "source_proposal_id IS NULL OR copied_at_utc IS NOT NULL");

            migrationBuilder.AddForeignKey(
                name: "FK_experience_proposals_experience_proposals_source_proposal_id",
                table: "experience_proposals",
                column: "source_proposal_id",
                principalTable: "experience_proposals",
                principalColumn: "id",
                onDelete: ReferentialAction.SetNull);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_experience_proposals_experience_proposals_source_proposal_id",
                table: "experience_proposals");

            migrationBuilder.DropIndex(
                name: "IX_experience_proposals_source_proposal_id",
                table: "experience_proposals");

            migrationBuilder.DropCheckConstraint(
                name: "ck_experience_proposals_copy_metadata",
                table: "experience_proposals");

            migrationBuilder.DropColumn(
                name: "copied_at_utc",
                table: "experience_proposals");

            migrationBuilder.DropColumn(
                name: "source_proposal_id",
                table: "experience_proposals");
        }
    }
}
