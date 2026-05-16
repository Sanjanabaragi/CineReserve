using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CineReserveAPI.DAL.Migrations
{
    /// <inheritdoc />
    public partial class AddedIndexes : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "IX_TicketDetails_ShowtimeId",
                table: "TicketDetails",
                column: "ShowtimeId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_TicketDetails_ShowtimeId",
                table: "TicketDetails");
        }
    }
}
