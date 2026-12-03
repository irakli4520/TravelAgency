using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TravelAgency.Repositories.Migrations
{
    /// <inheritdoc />
    public partial class FixTableNames : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Tours_Cities_CitiesId",
                table: "Tours");

            migrationBuilder.DropForeignKey(
                name: "FK_Tours_Tourists_TouristsId",
                table: "Tours");

            migrationBuilder.DropTable(
                name: "CityTours");

            migrationBuilder.DropIndex(
                name: "IX_Tours_CitiesId",
                table: "Tours");

            migrationBuilder.DropColumn(
                name: "CitiesId",
                table: "Tours");

            migrationBuilder.DropColumn(
                name: "End",
                table: "Tours");

            migrationBuilder.DropColumn(
                name: "Start",
                table: "Tours");

            migrationBuilder.RenameColumn(
                name: "TouristsId",
                table: "Tours",
                newName: "CityId");

            migrationBuilder.RenameIndex(
                name: "IX_Tours_TouristsId",
                table: "Tours",
                newName: "IX_Tours_CityId");

            migrationBuilder.RenameColumn(
                name: "Country",
                table: "Countries",
                newName: "CountryName");

            migrationBuilder.RenameColumn(
                name: "City",
                table: "Cities",
                newName: "CityName");

            migrationBuilder.CreateTable(
                name: "TourCities",
                columns: table => new
                {
                    CityId = table.Column<int>(type: "int", nullable: false),
                    TourId = table.Column<int>(type: "int", nullable: false),
                    Duration = table.Column<int>(type: "int", nullable: false),
                    TouristId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TourCities", x => new { x.CityId, x.TourId });
                    table.ForeignKey(
                        name: "FK_TourCities_Cities_CityId",
                        column: x => x.CityId,
                        principalTable: "Cities",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_TourCities_Tourists_TouristId",
                        column: x => x.TouristId,
                        principalTable: "Tourists",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_TourCities_Tours_TourId",
                        column: x => x.TourId,
                        principalTable: "Tours",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "TouristTour",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TouristId = table.Column<int>(type: "int", nullable: false),
                    TourId = table.Column<int>(type: "int", nullable: false),
                    BookingDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    StartTour = table.Column<DateTime>(type: "datetime2", nullable: false),
                    EndTour = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TouristTour", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TouristTour_Tourists_TouristId",
                        column: x => x.TouristId,
                        principalTable: "Tourists",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_TouristTour_Tours_TourId",
                        column: x => x.TourId,
                        principalTable: "Tours",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_TourCities_TourId",
                table: "TourCities",
                column: "TourId");

            migrationBuilder.CreateIndex(
                name: "IX_TourCities_TouristId",
                table: "TourCities",
                column: "TouristId");

            migrationBuilder.CreateIndex(
                name: "IX_TouristTour_TourId",
                table: "TouristTour",
                column: "TourId");

            migrationBuilder.CreateIndex(
                name: "IX_TouristTour_TouristId",
                table: "TouristTour",
                column: "TouristId");

            migrationBuilder.AddForeignKey(
                name: "FK_Tours_Cities_CityId",
                table: "Tours",
                column: "CityId",
                principalTable: "Cities",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Tours_Cities_CityId",
                table: "Tours");

            migrationBuilder.DropTable(
                name: "TourCities");

            migrationBuilder.DropTable(
                name: "TouristTour");

            migrationBuilder.RenameColumn(
                name: "CityId",
                table: "Tours",
                newName: "TouristsId");

            migrationBuilder.RenameIndex(
                name: "IX_Tours_CityId",
                table: "Tours",
                newName: "IX_Tours_TouristsId");

            migrationBuilder.RenameColumn(
                name: "CountryName",
                table: "Countries",
                newName: "Country");

            migrationBuilder.RenameColumn(
                name: "CityName",
                table: "Cities",
                newName: "City");

            migrationBuilder.AddColumn<int>(
                name: "CitiesId",
                table: "Tours",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "End",
                table: "Tours",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<DateTime>(
                name: "Start",
                table: "Tours",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.CreateTable(
                name: "CityTours",
                columns: table => new
                {
                    CityId = table.Column<int>(type: "int", nullable: false),
                    TourId = table.Column<int>(type: "int", nullable: false),
                    Duration = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CityTours", x => new { x.CityId, x.TourId });
                    table.ForeignKey(
                        name: "FK_CityTours_Cities_CityId",
                        column: x => x.CityId,
                        principalTable: "Cities",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_CityTours_Tours_TourId",
                        column: x => x.TourId,
                        principalTable: "Tours",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Tours_CitiesId",
                table: "Tours",
                column: "CitiesId");

            migrationBuilder.CreateIndex(
                name: "IX_CityTours_TourId",
                table: "CityTours",
                column: "TourId");

            migrationBuilder.AddForeignKey(
                name: "FK_Tours_Cities_CitiesId",
                table: "Tours",
                column: "CitiesId",
                principalTable: "Cities",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Tours_Tourists_TouristsId",
                table: "Tours",
                column: "TouristsId",
                principalTable: "Tourists",
                principalColumn: "Id");
        }
    }
}
