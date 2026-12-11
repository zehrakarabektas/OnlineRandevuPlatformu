using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RandevuPlatformuAPI.Migrations
{
    /// <inheritdoc />
    public partial class AddLockoutParameters : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_EmailLogs_Appointments_AppointmentId1",
                table: "EmailLogs");

            migrationBuilder.DropIndex(
                name: "IX_EmailLogs_AppointmentId1",
                table: "EmailLogs");

            migrationBuilder.DropColumn(
                name: "AppointmentId1",
                table: "EmailLogs");

            migrationBuilder.AddColumn<int>(
                name: "FailedLoginCount",
                table: "Users",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "LockoutEnd",
                table: "Users",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "AppointmentId",
                table: "EmailLogs",
                type: "int",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.CreateIndex(
                name: "IX_EmailLogs_AppointmentId",
                table: "EmailLogs",
                column: "AppointmentId");

            migrationBuilder.AddForeignKey(
                name: "FK_EmailLogs_Appointments_AppointmentId",
                table: "EmailLogs",
                column: "AppointmentId",
                principalTable: "Appointments",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_EmailLogs_Appointments_AppointmentId",
                table: "EmailLogs");

            migrationBuilder.DropIndex(
                name: "IX_EmailLogs_AppointmentId",
                table: "EmailLogs");

            migrationBuilder.DropColumn(
                name: "FailedLoginCount",
                table: "Users");

            migrationBuilder.DropColumn(
                name: "LockoutEnd",
                table: "Users");

            migrationBuilder.AlterColumn<string>(
                name: "AppointmentId",
                table: "EmailLogs",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddColumn<int>(
                name: "AppointmentId1",
                table: "EmailLogs",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_EmailLogs_AppointmentId1",
                table: "EmailLogs",
                column: "AppointmentId1");

            migrationBuilder.AddForeignKey(
                name: "FK_EmailLogs_Appointments_AppointmentId1",
                table: "EmailLogs",
                column: "AppointmentId1",
                principalTable: "Appointments",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
