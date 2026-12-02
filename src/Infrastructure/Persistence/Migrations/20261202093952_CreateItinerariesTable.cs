using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TouristItineraries.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class CreateItinerariesTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "itineraries",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    title = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    theme = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    description = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: false),
                    geographic_area = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    travel_mode = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    estimated_duration = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    status = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    participation_status = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    responsible_editor_id = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    created_at_utc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    updated_at_utc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_itineraries", x => x.id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_itineraries_responsible_editor_id",
                table: "itineraries",
                column: "responsible_editor_id");

            migrationBuilder.CreateIndex(
                name: "IX_itineraries_status",
                table: "itineraries",
                column: "status");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "itineraries");
        }
    }
}
