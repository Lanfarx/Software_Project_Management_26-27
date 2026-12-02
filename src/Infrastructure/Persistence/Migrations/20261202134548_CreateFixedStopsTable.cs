using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TouristItineraries.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class CreateFixedStopsTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<uint>(
                name: "xmin",
                table: "itineraries",
                type: "xid",
                rowVersion: true,
                nullable: false,
                defaultValue: 0u);

            migrationBuilder.CreateTable(
                name: "fixed_stops",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    itinerary_id = table.Column<Guid>(type: "uuid", nullable: false),
                    position = table.Column<int>(type: "integer", nullable: false),
                    name = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    description = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: false),
                    latitude = table.Column<double>(type: "double precision", nullable: false),
                    longitude = table.Column<double>(type: "double precision", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_fixed_stops", x => x.id);
                    table.CheckConstraint("ck_fixed_stops_latitude", "latitude BETWEEN -90 AND 90");
                    table.CheckConstraint("ck_fixed_stops_longitude", "longitude BETWEEN -180 AND 180");
                    table.CheckConstraint("ck_fixed_stops_position", "position > 0");
                    table.ForeignKey(
                        name: "FK_fixed_stops_itineraries_itinerary_id",
                        column: x => x.itinerary_id,
                        principalTable: "itineraries",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "ix_fixed_stops_itinerary_id_position",
                table: "fixed_stops",
                columns: new[] { "itinerary_id", "position" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "fixed_stops");

            migrationBuilder.DropColumn(
                name: "xmin",
                table: "itineraries");
        }
    }
}
