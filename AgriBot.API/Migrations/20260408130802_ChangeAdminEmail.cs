using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AgriBot.API.Migrations
{
    /// <inheritdoc />
    public partial class ChangeAdminEmail : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("00000000-0000-0000-0000-000000000001"),
                columns: new[] { "Email", "PasswordHash" },
                values: new object[] { "deleunicoleta20033002@gmail.com", "$2a$12$0yHvrShqoBGxlPEk1QPwIO3VQoM17moNxl.363h1RklLlNFfV/T6i" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("00000000-0000-0000-0000-000000000001"),
                columns: new[] { "Email", "PasswordHash" },
                values: new object[] { "nicoleta.deleu@isa.utm.md", "$2a$12$tSlXtLZn4czKucy5upc5UeimiNWxpLjBGWxEAYcl0y7mRY6208FGy" });
        }
    }
}
