using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace UmrahBookingSystem.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class UBS132_BookingFlowSchema : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "BookingDate",
                table: "Bookings");

            migrationBuilder.DropColumn(
                name: "Quantity",
                table: "BookingRooms");

            migrationBuilder.RenameColumn(
                name: "NumPassengers",
                table: "Bookings",
                newName: "SeatCount");

            migrationBuilder.AddColumn<int>(
                name: "BookingRoomId",
                table: "Passengers",
                type: "int",
                nullable: false);

            migrationBuilder.AddColumn<DateTimeOffset>(
                name: "HoldExpiresAt",
                table: "Bookings",
                type: "datetimeoffset",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "IdempotencyKey",
                table: "Bookings",
                type: "uniqueidentifier",
                nullable: false);

            migrationBuilder.AddColumn<decimal>(
                name: "InfantPrice",
                table: "Bookings",
                type: "decimal(18,2)",
                precision: 18,
                scale: 2,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Reference",
                table: "Bookings",
                type: "nvarchar(9)",
                maxLength: 9,
                nullable: false);

            migrationBuilder.AddColumn<string>(
                name: "RoomType",
                table: "BookingRooms",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: false);

            migrationBuilder.CreateIndex(
                name: "IX_Passengers_BookingRoomId",
                table: "Passengers",
                column: "BookingRoomId");

            migrationBuilder.CreateIndex(
                name: "IX_Bookings_IdempotencyKey",
                table: "Bookings",
                column: "IdempotencyKey",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Bookings_Reference",
                table: "Bookings",
                column: "Reference",
                unique: true);

            migrationBuilder.AddCheckConstraint(
                name: "CK_Bookings_SeatCount",
                table: "Bookings",
                sql: "[SeatCount] > 0");

            migrationBuilder.AddForeignKey(
                name: "FK_Passengers_BookingRooms_BookingRoomId",
                table: "Passengers",
                column: "BookingRoomId",
                principalTable: "BookingRooms",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Passengers_BookingRooms_BookingRoomId",
                table: "Passengers");

            migrationBuilder.DropIndex(
                name: "IX_Passengers_BookingRoomId",
                table: "Passengers");

            migrationBuilder.DropIndex(
                name: "IX_Bookings_IdempotencyKey",
                table: "Bookings");

            migrationBuilder.DropIndex(
                name: "IX_Bookings_Reference",
                table: "Bookings");

            migrationBuilder.DropCheckConstraint(
                name: "CK_Bookings_SeatCount",
                table: "Bookings");

            migrationBuilder.DropColumn(
                name: "BookingRoomId",
                table: "Passengers");

            migrationBuilder.DropColumn(
                name: "HoldExpiresAt",
                table: "Bookings");

            migrationBuilder.DropColumn(
                name: "IdempotencyKey",
                table: "Bookings");

            migrationBuilder.DropColumn(
                name: "InfantPrice",
                table: "Bookings");

            migrationBuilder.DropColumn(
                name: "Reference",
                table: "Bookings");

            migrationBuilder.DropColumn(
                name: "RoomType",
                table: "BookingRooms");

            migrationBuilder.RenameColumn(
                name: "SeatCount",
                table: "Bookings",
                newName: "NumPassengers");

            migrationBuilder.AddColumn<DateTime>(
                name: "BookingDate",
                table: "Bookings",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<int>(
                name: "Quantity",
                table: "BookingRooms",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }
    }
}
