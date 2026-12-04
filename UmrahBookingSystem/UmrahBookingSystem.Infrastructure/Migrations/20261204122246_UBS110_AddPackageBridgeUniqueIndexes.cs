using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace UmrahBookingSystem.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class UBS110_AddPackageBridgeUniqueIndexes : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_PackageServices_PackageId",
                table: "PackageServices");

            migrationBuilder.DropIndex(
                name: "IX_PackageActivities_PackageId",
                table: "PackageActivities");

            migrationBuilder.CreateIndex(
                name: "IX_PackageServices_PackageId_ServiceId",
                table: "PackageServices",
                columns: new[] { "PackageId", "ServiceId" },
                unique: true,
                filter: "[IsDeleted] = 0");

            migrationBuilder.CreateIndex(
                name: "IX_PackageActivities_PackageId_ActivityId",
                table: "PackageActivities",
                columns: new[] { "PackageId", "ActivityId" },
                unique: true,
                filter: "[IsDeleted] = 0");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_PackageServices_PackageId_ServiceId",
                table: "PackageServices");

            migrationBuilder.DropIndex(
                name: "IX_PackageActivities_PackageId_ActivityId",
                table: "PackageActivities");

            migrationBuilder.CreateIndex(
                name: "IX_PackageServices_PackageId",
                table: "PackageServices",
                column: "PackageId");

            migrationBuilder.CreateIndex(
                name: "IX_PackageActivities_PackageId",
                table: "PackageActivities",
                column: "PackageId");
        }
    }
}
