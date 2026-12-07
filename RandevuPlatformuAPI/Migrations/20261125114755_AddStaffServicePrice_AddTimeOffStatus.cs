using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RandevuPlatformuAPI.Migrations
{
    /// <inheritdoc />
    public partial class AddStaffServicePrice_AddTimeOffStatus : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<byte>(
                name: "Status",
                table: "TimeOffs",
                type: "tinyint",
                nullable: false,
                defaultValue: (byte)0);

            migrationBuilder.AddColumn<decimal>(
                name: "Price",
                table: "StaffServices",
                type: "decimal(10,2)",
                nullable: false,
                defaultValue: 0m);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Status",
                table: "TimeOffs");

            migrationBuilder.DropColumn(
                name: "Price",
                table: "StaffServices");
        }
    }
}
