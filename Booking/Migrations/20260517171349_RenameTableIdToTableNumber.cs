using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Booking.Migrations
{
    /// <inheritdoc />
    public partial class RenameTableIdToTableNumber : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddUniqueConstraint(
                name: "AK_Tables_TableNumber",
                table: "Tables",
                column: "TableNumber");

            migrationBuilder.CreateIndex(
                name: "IX_Bookings_TableNumber",
                table: "Bookings",
                column: "TableNumber");

            migrationBuilder.AddForeignKey(
                name: "FK_Bookings_Tables_TableNumber",
                table: "Bookings",
                column: "TableNumber",
                principalTable: "Tables",
                principalColumn: "TableNumber",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Bookings_Tables_TableNumber",
                table: "Bookings");

            migrationBuilder.DropUniqueConstraint(
                name: "AK_Tables_TableNumber",
                table: "Tables");

            migrationBuilder.DropIndex(
                name: "IX_Bookings_TableNumber",
                table: "Bookings");
        }
    }
}
