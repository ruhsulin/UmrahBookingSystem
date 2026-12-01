using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace UmrahBookingSystem.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class UBS112_AddPackageHotelNightsAndStayOrder : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_PackageHotels_PackageId",
                table: "PackageHotels");

            migrationBuilder.AddColumn<int>(
                name: "Nights",
                table: "PackageHotels",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "StayOrder",
                table: "PackageHotels",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_PackageHotels_PackageId_HotelId",
                table: "PackageHotels",
                columns: new[] { "PackageId", "HotelId" },
                unique: true,
                filter: "[IsDeleted] = 0");

            migrationBuilder.CreateIndex(
                name: "IX_PackageHotels_PackageId_StayOrder",
                table: "PackageHotels",
                columns: new[] { "PackageId", "StayOrder" },
                unique: true,
                filter: "[IsDeleted] = 0");

            migrationBuilder.AddCheckConstraint(
                name: "CK_PackageHotels_Nights",
                table: "PackageHotels",
                sql: "[Nights] > 0");

            migrationBuilder.AddCheckConstraint(
                name: "CK_PackageHotels_StayOrder",
                table: "PackageHotels",
                sql: "[StayOrder] > 0");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_PackageHotels_PackageId_HotelId",
                table: "PackageHotels");

            migrationBuilder.DropIndex(
                name: "IX_PackageHotels_PackageId_StayOrder",
                table: "PackageHotels");

            migrationBuilder.DropCheckConstraint(
                name: "CK_PackageHotels_Nights",
                table: "PackageHotels");

            migrationBuilder.DropCheckConstraint(
                name: "CK_PackageHotels_StayOrder",
                table: "PackageHotels");

            migrationBuilder.DropColumn(
                name: "Nights",
                table: "PackageHotels");

            migrationBuilder.DropColumn(
                name: "StayOrder",
                table: "PackageHotels");

            migrationBuilder.CreateIndex(
                name: "IX_PackageHotels_PackageId",
                table: "PackageHotels",
                column: "PackageId");
        }
    }
}
