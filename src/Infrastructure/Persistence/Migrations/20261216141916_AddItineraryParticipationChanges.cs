using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TouristItineraries.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddItineraryParticipationChanges : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "itinerary_participation_changes",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    itinerary_id = table.Column<Guid>(type: "uuid", nullable: false),
                    editor_id = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    previous_status = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    new_status = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    changed_at_utc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_itinerary_participation_changes", x => x.id);
                    table.ForeignKey(
                        name: "FK_itinerary_participation_changes_itineraries_itinerary_id",
                        column: x => x.itinerary_id,
                        principalTable: "itineraries",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_itinerary_participation_changes_itinerary_id_changed_at_utc",
                table: "itinerary_participation_changes",
                columns: new[] { "itinerary_id", "changed_at_utc" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "itinerary_participation_changes");
        }
    }
}
