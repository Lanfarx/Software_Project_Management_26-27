using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TouristItineraries.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddExperienceProposals : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "experience_proposals",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    itinerary_id = table.Column<Guid>(type: "uuid", nullable: false),
                    from_stop_id = table.Column<Guid>(type: "uuid", nullable: false),
                    to_stop_id = table.Column<Guid>(type: "uuid", nullable: false),
                    operator_id = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    title = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    description = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: false),
                    location_label = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                    pricing = table.Column<string>(type: "character varying(16)", maxLength: 16, nullable: false),
                    price_eur = table.Column<decimal>(type: "numeric", nullable: false),
                    duration_minutes = table.Column<int>(type: "integer", nullable: true),
                    status = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    created_at_utc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    updated_at_utc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    xmin = table.Column<uint>(type: "xid", rowVersion: true, nullable: false),
                    latitude = table.Column<double>(type: "double precision", nullable: false),
                    longitude = table.Column<double>(type: "double precision", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_experience_proposals", x => x.id);
                    table.ForeignKey(
                        name: "FK_experience_proposals_fixed_stops_from_stop_id",
                        column: x => x.from_stop_id,
                        principalTable: "fixed_stops",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "FK_experience_proposals_fixed_stops_to_stop_id",
                        column: x => x.to_stop_id,
                        principalTable: "fixed_stops",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "FK_experience_proposals_itineraries_itinerary_id",
                        column: x => x.itinerary_id,
                        principalTable: "itineraries",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "experience_proposal_time_slots",
                columns: table => new
                {
                    day = table.Column<string>(type: "character varying(9)", maxLength: 9, nullable: false),
                    starts_at_ticks = table.Column<long>(type: "bigint", nullable: false),
                    proposal_id = table.Column<Guid>(type: "uuid", nullable: false),
                    ends_at_ticks = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_experience_proposal_time_slots", x => new { x.proposal_id, x.day, x.starts_at_ticks });
                    table.ForeignKey(
                        name: "FK_experience_proposal_time_slots_experience_proposals_proposa~",
                        column: x => x.proposal_id,
                        principalTable: "experience_proposals",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_experience_proposals_from_stop_id",
                table: "experience_proposals",
                column: "from_stop_id");

            migrationBuilder.CreateIndex(
                name: "IX_experience_proposals_itinerary_id_status",
                table: "experience_proposals",
                columns: new[] { "itinerary_id", "status" });

            migrationBuilder.CreateIndex(
                name: "IX_experience_proposals_to_stop_id",
                table: "experience_proposals",
                column: "to_stop_id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "experience_proposal_time_slots");

            migrationBuilder.DropTable(
                name: "experience_proposals");
        }
    }
}
