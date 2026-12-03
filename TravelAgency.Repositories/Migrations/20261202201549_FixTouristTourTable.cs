using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TravelAgency.Repositories.Migrations
{
    /// <inheritdoc />
    public partial class FixTouristTourTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_TouristTour_Tourists_TouristId",
                table: "TouristTour");

            migrationBuilder.DropForeignKey(
                name: "FK_TouristTour_Tours_TourId",
                table: "TouristTour");

            migrationBuilder.DropPrimaryKey(
                name: "PK_TouristTour",
                table: "TouristTour");

            migrationBuilder.DropIndex(
                name: "IX_TouristTour_TouristId",
                table: "TouristTour");

            migrationBuilder.DropColumn(
                name: "Id",
                table: "TouristTour");

            migrationBuilder.RenameTable(
                name: "TouristTour",
                newName: "TouristTours");

            migrationBuilder.RenameIndex(
                name: "IX_TouristTour_TourId",
                table: "TouristTours",
                newName: "IX_TouristTours_TourId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_TouristTours",
                table: "TouristTours",
                columns: new[] { "TouristId", "TourId" });

            migrationBuilder.AddForeignKey(
                name: "FK_TouristTours_Tourists_TouristId",
                table: "TouristTours",
                column: "TouristId",
                principalTable: "Tourists",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_TouristTours_Tours_TourId",
                table: "TouristTours",
                column: "TourId",
                principalTable: "Tours",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_TouristTours_Tourists_TouristId",
                table: "TouristTours");

            migrationBuilder.DropForeignKey(
                name: "FK_TouristTours_Tours_TourId",
                table: "TouristTours");

            migrationBuilder.DropPrimaryKey(
                name: "PK_TouristTours",
                table: "TouristTours");

            migrationBuilder.RenameTable(
                name: "TouristTours",
                newName: "TouristTour");

            migrationBuilder.RenameIndex(
                name: "IX_TouristTours_TourId",
                table: "TouristTour",
                newName: "IX_TouristTour_TourId");

            migrationBuilder.AddColumn<int>(
                name: "Id",
                table: "TouristTour",
                type: "int",
                nullable: false,
                defaultValue: 0)
                .Annotation("SqlServer:Identity", "1, 1");

            migrationBuilder.AddPrimaryKey(
                name: "PK_TouristTour",
                table: "TouristTour",
                column: "Id");

            migrationBuilder.CreateIndex(
                name: "IX_TouristTour_TouristId",
                table: "TouristTour",
                column: "TouristId");

            migrationBuilder.AddForeignKey(
                name: "FK_TouristTour_Tourists_TouristId",
                table: "TouristTour",
                column: "TouristId",
                principalTable: "Tourists",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_TouristTour_Tours_TourId",
                table: "TouristTour",
                column: "TourId",
                principalTable: "Tours",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
