using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AgriBot.API.Migrations
{
    /// <inheritdoc />
    public partial class AddTelegramHandle : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "TelegramChatId",
                table: "Users",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "TelegramHandle",
                table: "Users",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("00000000-0000-0000-0000-000000000001"),
                columns: new[] { "PasswordHash", "TelegramChatId", "TelegramHandle" },
                values: new object[] { "$2a$12$PhFBjFbYSnWYa0sbysbQ4ewGc7VoMaE5hDKS7.l.GneUS58U4muOS", null, null });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "TelegramChatId",
                table: "Users");

            migrationBuilder.DropColumn(
                name: "TelegramHandle",
                table: "Users");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("00000000-0000-0000-0000-000000000001"),
                column: "PasswordHash",
                value: "$2a$12$a5Z/sUHr/Dks4d5WXDiuzOlFCrVPcnCPWkrY72Vr7LTuS531cptae");
        }
    }
}
