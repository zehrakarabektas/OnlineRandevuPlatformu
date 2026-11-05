using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RandevuPlatformuAPI.Migrations
{
    /// <inheritdoc />
    public partial class Entity_Name_Change : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Appointments_Customers_CustomersId",
                table: "Appointments");

            migrationBuilder.DropForeignKey(
                name: "FK_Appointments_Services_ServicesId",
                table: "Appointments");

            migrationBuilder.DropForeignKey(
                name: "FK_Staff_Users_UsersId",
                table: "Staff");

            migrationBuilder.DropTable(
                name: "RefreshTokens");

            migrationBuilder.RenameColumn(
                name: "UsersId",
                table: "Staff",
                newName: "UserId1");

            migrationBuilder.RenameIndex(
                name: "IX_Staff_UsersId",
                table: "Staff",
                newName: "IX_Staff_UserId1");

            migrationBuilder.RenameColumn(
                name: "ServicesId",
                table: "Appointments",
                newName: "ServiceId1");

            migrationBuilder.RenameColumn(
                name: "CustomersId",
                table: "Appointments",
                newName: "CustomerId1");

            migrationBuilder.RenameIndex(
                name: "IX_Appointments_ServicesId",
                table: "Appointments",
                newName: "IX_Appointments_ServiceId1");

            migrationBuilder.RenameIndex(
                name: "IX_Appointments_CustomersId",
                table: "Appointments",
                newName: "IX_Appointments_CustomerId1");

            migrationBuilder.CreateTable(
                name: "RefreshToken",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<int>(type: "int", nullable: false),
                    TokenHash = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    ExpiresAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    RevokedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RefreshToken", x => x.Id);
                    table.ForeignKey(
                        name: "FK_RefreshToken_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_RefreshToken_UserId",
                table: "RefreshToken",
                column: "UserId");

            migrationBuilder.AddForeignKey(
                name: "FK_Appointments_Customers_CustomerId1",
                table: "Appointments",
                column: "CustomerId1",
                principalTable: "Customers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Appointments_Services_ServiceId1",
                table: "Appointments",
                column: "ServiceId1",
                principalTable: "Services",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Staff_Users_UserId1",
                table: "Staff",
                column: "UserId1",
                principalTable: "Users",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Appointments_Customers_CustomerId1",
                table: "Appointments");

            migrationBuilder.DropForeignKey(
                name: "FK_Appointments_Services_ServiceId1",
                table: "Appointments");

            migrationBuilder.DropForeignKey(
                name: "FK_Staff_Users_UserId1",
                table: "Staff");

            migrationBuilder.DropTable(
                name: "RefreshToken");

            migrationBuilder.RenameColumn(
                name: "UserId1",
                table: "Staff",
                newName: "UsersId");

            migrationBuilder.RenameIndex(
                name: "IX_Staff_UserId1",
                table: "Staff",
                newName: "IX_Staff_UsersId");

            migrationBuilder.RenameColumn(
                name: "ServiceId1",
                table: "Appointments",
                newName: "ServicesId");

            migrationBuilder.RenameColumn(
                name: "CustomerId1",
                table: "Appointments",
                newName: "CustomersId");

            migrationBuilder.RenameIndex(
                name: "IX_Appointments_ServiceId1",
                table: "Appointments",
                newName: "IX_Appointments_ServicesId");

            migrationBuilder.RenameIndex(
                name: "IX_Appointments_CustomerId1",
                table: "Appointments",
                newName: "IX_Appointments_CustomersId");

            migrationBuilder.CreateTable(
                name: "RefreshTokens",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<int>(type: "int", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ExpiresAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    RevokedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    TokenHash = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RefreshTokens", x => x.Id);
                    table.ForeignKey(
                        name: "FK_RefreshTokens_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_RefreshTokens_UserId",
                table: "RefreshTokens",
                column: "UserId");

            migrationBuilder.AddForeignKey(
                name: "FK_Appointments_Customers_CustomersId",
                table: "Appointments",
                column: "CustomersId",
                principalTable: "Customers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Appointments_Services_ServicesId",
                table: "Appointments",
                column: "ServicesId",
                principalTable: "Services",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Staff_Users_UsersId",
                table: "Staff",
                column: "UsersId",
                principalTable: "Users",
                principalColumn: "Id");
        }
    }
}
