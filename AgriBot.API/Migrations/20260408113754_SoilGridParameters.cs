using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AgriBot.API.Migrations
{
    /// <inheritdoc />
    public partial class SoilGridParameters : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<double>(
                name: "MaxPh",
                table: "Crops",
                type: "float",
                nullable: false,
                defaultValue: 0.0);

            migrationBuilder.AddColumn<double>(
                name: "MaxSoc",
                table: "Crops",
                type: "float",
                nullable: false,
                defaultValue: 0.0);

            migrationBuilder.AddColumn<double>(
                name: "MinPh",
                table: "Crops",
                type: "float",
                nullable: false,
                defaultValue: 0.0);

            migrationBuilder.AddColumn<double>(
                name: "MinSoc",
                table: "Crops",
                type: "float",
                nullable: false,
                defaultValue: 0.0);

            migrationBuilder.UpdateData(
                table: "Crops",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "MaxPh", "MaxSoc", "MinPh", "MinSoc" },
                values: new object[] { 7.5, 1000.0, 5.5, 150.0 });

            migrationBuilder.UpdateData(
                table: "Crops",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "MaxPh", "MaxSoc", "MinPh", "MinSoc" },
                values: new object[] { 7.5, 1000.0, 5.5, 150.0 });

            migrationBuilder.UpdateData(
                table: "Crops",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "MaxPh", "MaxSoc", "MinPh", "MinSoc" },
                values: new object[] { 7.5, 1000.0, 5.5, 150.0 });

            migrationBuilder.UpdateData(
                table: "Crops",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "MaxPh", "MaxSoc", "MinPh", "MinSoc" },
                values: new object[] { 7.5, 1000.0, 5.5, 150.0 });

            migrationBuilder.UpdateData(
                table: "Crops",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "MaxPh", "MaxSoc", "MinPh", "MinSoc" },
                values: new object[] { 7.5, 1000.0, 5.5, 150.0 });

            migrationBuilder.UpdateData(
                table: "Crops",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "MaxPh", "MaxSoc", "MinPh", "MinSoc" },
                values: new object[] { 7.5, 1000.0, 5.5, 150.0 });

            migrationBuilder.UpdateData(
                table: "Crops",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "MaxPh", "MaxSoc", "MinPh", "MinSoc" },
                values: new object[] { 7.5, 1000.0, 5.5, 150.0 });

            migrationBuilder.UpdateData(
                table: "Crops",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "MaxPh", "MaxSoc", "MinPh", "MinSoc" },
                values: new object[] { 7.5, 1000.0, 5.5, 150.0 });

            migrationBuilder.UpdateData(
                table: "Crops",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "MaxPh", "MaxSoc", "MinPh", "MinSoc" },
                values: new object[] { 7.5, 1000.0, 5.5, 150.0 });

            migrationBuilder.UpdateData(
                table: "Crops",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "MaxPh", "MaxSoc", "MinPh", "MinSoc" },
                values: new object[] { 7.5, 1000.0, 5.5, 150.0 });

            migrationBuilder.UpdateData(
                table: "Crops",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "MaxPh", "MaxSoc", "MinPh", "MinSoc" },
                values: new object[] { 7.5, 1000.0, 5.5, 150.0 });

            migrationBuilder.UpdateData(
                table: "Crops",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "MaxPh", "MaxSoc", "MinPh", "MinSoc" },
                values: new object[] { 7.5, 1000.0, 5.5, 150.0 });

            migrationBuilder.UpdateData(
                table: "Crops",
                keyColumn: "Id",
                keyValue: 13,
                columns: new[] { "MaxPh", "MaxSoc", "MinPh", "MinSoc" },
                values: new object[] { 7.5, 1000.0, 5.5, 150.0 });

            migrationBuilder.UpdateData(
                table: "Crops",
                keyColumn: "Id",
                keyValue: 14,
                columns: new[] { "MaxPh", "MaxSoc", "MinPh", "MinSoc" },
                values: new object[] { 7.5, 1000.0, 5.5, 150.0 });

            migrationBuilder.UpdateData(
                table: "Crops",
                keyColumn: "Id",
                keyValue: 15,
                columns: new[] { "MaxPh", "MaxSoc", "MinPh", "MinSoc" },
                values: new object[] { 7.5, 1000.0, 5.5, 150.0 });

            migrationBuilder.UpdateData(
                table: "Crops",
                keyColumn: "Id",
                keyValue: 16,
                columns: new[] { "MaxPh", "MaxSoc", "MinPh", "MinSoc" },
                values: new object[] { 7.5, 1000.0, 5.5, 150.0 });

            migrationBuilder.UpdateData(
                table: "Crops",
                keyColumn: "Id",
                keyValue: 17,
                columns: new[] { "MaxPh", "MaxSoc", "MinPh", "MinSoc" },
                values: new object[] { 7.5, 1000.0, 5.5, 150.0 });

            migrationBuilder.UpdateData(
                table: "Crops",
                keyColumn: "Id",
                keyValue: 18,
                columns: new[] { "MaxPh", "MaxSoc", "MinPh", "MinSoc" },
                values: new object[] { 7.5, 1000.0, 5.5, 150.0 });

            migrationBuilder.UpdateData(
                table: "Crops",
                keyColumn: "Id",
                keyValue: 19,
                columns: new[] { "MaxPh", "MaxSoc", "MinPh", "MinSoc" },
                values: new object[] { 7.5, 1000.0, 5.5, 150.0 });

            migrationBuilder.UpdateData(
                table: "Crops",
                keyColumn: "Id",
                keyValue: 20,
                columns: new[] { "MaxPh", "MaxSoc", "MinPh", "MinSoc" },
                values: new object[] { 7.5, 1000.0, 5.5, 150.0 });

            migrationBuilder.UpdateData(
                table: "Crops",
                keyColumn: "Id",
                keyValue: 21,
                columns: new[] { "MaxPh", "MaxSoc", "MinPh", "MinSoc" },
                values: new object[] { 7.5, 1000.0, 5.5, 150.0 });

            migrationBuilder.UpdateData(
                table: "Crops",
                keyColumn: "Id",
                keyValue: 22,
                columns: new[] { "MaxPh", "MaxSoc", "MinPh", "MinSoc" },
                values: new object[] { 7.5, 1000.0, 5.5, 150.0 });

            migrationBuilder.UpdateData(
                table: "Crops",
                keyColumn: "Id",
                keyValue: 23,
                columns: new[] { "MaxPh", "MaxSoc", "MinPh", "MinSoc" },
                values: new object[] { 7.5, 1000.0, 5.5, 150.0 });

            migrationBuilder.UpdateData(
                table: "Crops",
                keyColumn: "Id",
                keyValue: 24,
                columns: new[] { "MaxPh", "MaxSoc", "MinPh", "MinSoc" },
                values: new object[] { 7.5, 1000.0, 5.5, 150.0 });

            migrationBuilder.UpdateData(
                table: "Crops",
                keyColumn: "Id",
                keyValue: 25,
                columns: new[] { "MaxPh", "MaxSoc", "MinPh", "MinSoc" },
                values: new object[] { 7.5, 1000.0, 5.5, 150.0 });

            migrationBuilder.UpdateData(
                table: "Crops",
                keyColumn: "Id",
                keyValue: 26,
                columns: new[] { "MaxPh", "MaxSoc", "MinPh", "MinSoc" },
                values: new object[] { 7.5, 1000.0, 5.5, 150.0 });

            migrationBuilder.UpdateData(
                table: "Crops",
                keyColumn: "Id",
                keyValue: 27,
                columns: new[] { "MaxPh", "MaxSoc", "MinPh", "MinSoc" },
                values: new object[] { 7.5, 1000.0, 5.5, 150.0 });

            migrationBuilder.UpdateData(
                table: "Crops",
                keyColumn: "Id",
                keyValue: 28,
                columns: new[] { "MaxPh", "MaxSoc", "MinPh", "MinSoc" },
                values: new object[] { 7.5, 1000.0, 5.5, 150.0 });

            migrationBuilder.UpdateData(
                table: "Crops",
                keyColumn: "Id",
                keyValue: 29,
                columns: new[] { "MaxPh", "MaxSoc", "MinPh", "MinSoc" },
                values: new object[] { 7.5, 1000.0, 5.5, 150.0 });

            migrationBuilder.UpdateData(
                table: "Crops",
                keyColumn: "Id",
                keyValue: 30,
                columns: new[] { "MaxPh", "MaxSoc", "MinPh", "MinSoc" },
                values: new object[] { 7.5, 1000.0, 5.5, 150.0 });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("00000000-0000-0000-0000-000000000001"),
                column: "PasswordHash",
                value: "$2a$12$a5Z/sUHr/Dks4d5WXDiuzOlFCrVPcnCPWkrY72Vr7LTuS531cptae");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "MaxPh",
                table: "Crops");

            migrationBuilder.DropColumn(
                name: "MaxSoc",
                table: "Crops");

            migrationBuilder.DropColumn(
                name: "MinPh",
                table: "Crops");

            migrationBuilder.DropColumn(
                name: "MinSoc",
                table: "Crops");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("00000000-0000-0000-0000-000000000001"),
                column: "PasswordHash",
                value: "$2a$12$gJe6bUnIHmu7ZXU0M2KUXumiC234Cc9hw4HGSSveNB032Q38csviO");
        }
    }
}
