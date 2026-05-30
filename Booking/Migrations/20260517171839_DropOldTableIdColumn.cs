using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Booking.Migrations
{
    /// <inheritdoc />
    public partial class DropOldTableIdColumn : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // 1. Drop the old foreign key relationship constraint first
            migrationBuilder.DropForeignKey(
                name: "FK_Bookings_Tables_TableId",
                table: "Bookings");

            // 2. Drop the old database search index next
            migrationBuilder.DropIndex(
                name: "IX_Bookings_TableId",
                table: "Bookings");

            // 3. Now that it's completely isolated, drop the column!
            migrationBuilder.DropColumn(
                name: "TableId",
                table: "Bookings");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // Recreate everything in exact reverse order if you ever roll back
            migrationBuilder.AddColumn<int>(
                name: "TableId",
                table: "Bookings",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Bookings_TableId",
                table: "Bookings",
                column: "TableId");

            migrationBuilder.AddForeignKey(
                name: "FK_Bookings_Tables_TableId",
                table: "Bookings",
                column: "TableId",
                principalTable: "Tables",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade); // or Restrict depending on your old setup
        }
    }
}
