using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RandevuPlatformuAPI.Migrations
{
    /// <inheritdoc />
    public partial class DiscountIndexFix : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Discounts_BusinessId_ServiceId",
                table: "Discounts");

            migrationBuilder.CreateIndex(
                name: "IX_Discounts_BusinessId_ServiceId",
                table: "Discounts",
                columns: new[] { "BusinessId", "ServiceId" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Discounts_BusinessId_ServiceId",
                table: "Discounts");

            migrationBuilder.CreateIndex(
                name: "IX_Discounts_BusinessId_ServiceId",
                table: "Discounts",
                columns: new[] { "BusinessId", "ServiceId" },
                unique: true,
                filter: "[ServiceId] IS NOT NULL");
        }
    }
}
