using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AgriBot.API.Migrations
{
    /// <inheritdoc />
    public partial class AddAdditionalSeedData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Crops",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "LikeabilityModifier", "ProductPricePerTonMdl", "SeedPricePerHectareMdl" },
                values: new object[] { 1.0, 3600m, 1800m });

            migrationBuilder.UpdateData(
                table: "Crops",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "LikeabilityModifier", "ProductPricePerTonMdl", "SeedPricePerHectareMdl" },
                values: new object[] { 0.90000000000000002, 3200m, 1500m });

            migrationBuilder.UpdateData(
                table: "Crops",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "LikeabilityModifier", "ProductPricePerTonMdl", "SeedPricePerHectareMdl" },
                values: new object[] { 1.2, 3500m, 2200m });

            migrationBuilder.UpdateData(
                table: "Crops",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "LikeabilityModifier", "ProductPricePerTonMdl", "SeedPricePerHectareMdl" },
                values: new object[] { 1.1000000000000001, 8000m, 2500m });

            migrationBuilder.UpdateData(
                table: "Crops",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "LikeabilityModifier", "ProductPricePerTonMdl", "SeedPricePerHectareMdl" },
                values: new object[] { 0.80000000000000004, 8500m, 1200m });

            migrationBuilder.UpdateData(
                table: "Crops",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "LikeabilityModifier", "ProductPricePerTonMdl", "SeedPricePerHectareMdl" },
                values: new object[] { 0.69999999999999996, 9000m, 1400m });

            migrationBuilder.UpdateData(
                table: "Crops",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "LikeabilityModifier", "ProductPricePerTonMdl", "SeedPricePerHectareMdl" },
                values: new object[] { 0.59999999999999998, 4500m, 1000m });

            migrationBuilder.UpdateData(
                table: "Crops",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "LikeabilityModifier", "ProductPricePerTonMdl", "SeedPricePerHectareMdl" },
                values: new object[] { 0.5, 800m, 3000m });

            migrationBuilder.UpdateData(
                table: "Crops",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "LikeabilityModifier", "ProductPricePerTonMdl", "SeedPricePerHectareMdl" },
                values: new object[] { 1.3, 5000m, 15000m });

            migrationBuilder.UpdateData(
                table: "Crops",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "LikeabilityModifier", "ProductPricePerTonMdl", "SeedPricePerHectareMdl" },
                values: new object[] { 1.1000000000000001, 6000m, 8000m });

            migrationBuilder.UpdateData(
                table: "Crops",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "LikeabilityModifier", "ProductPricePerTonMdl", "SeedPricePerHectareMdl" },
                values: new object[] { 1.5, 8000m, 40000m });

            migrationBuilder.UpdateData(
                table: "Crops",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "LikeabilityModifier", "ProductPricePerTonMdl", "SeedPricePerHectareMdl" },
                values: new object[] { 1.2, 10000m, 30000m });

            migrationBuilder.UpdateData(
                table: "Crops",
                keyColumn: "Id",
                keyValue: 13,
                columns: new[] { "LikeabilityModifier", "ProductPricePerTonMdl", "SeedPricePerHectareMdl" },
                values: new object[] { 1.3, 18000m, 35000m });

            migrationBuilder.UpdateData(
                table: "Crops",
                keyColumn: "Id",
                keyValue: 14,
                columns: new[] { "LikeabilityModifier", "ProductPricePerTonMdl", "SeedPricePerHectareMdl" },
                values: new object[] { 1.8, 25000m, 60000m });

            migrationBuilder.UpdateData(
                table: "Crops",
                keyColumn: "Id",
                keyValue: 15,
                columns: new[] { "LikeabilityModifier", "ProductPricePerTonMdl", "SeedPricePerHectareMdl" },
                values: new object[] { 1.6000000000000001, 40000m, 45000m });

            migrationBuilder.UpdateData(
                table: "Crops",
                keyColumn: "Id",
                keyValue: 16,
                columns: new[] { "LikeabilityModifier", "ProductPricePerTonMdl", "SeedPricePerHectareMdl" },
                values: new object[] { 1.3999999999999999, 8000m, 12000m });

            migrationBuilder.UpdateData(
                table: "Crops",
                keyColumn: "Id",
                keyValue: 17,
                columns: new[] { "LikeabilityModifier", "ProductPricePerTonMdl", "SeedPricePerHectareMdl" },
                values: new object[] { 1.2, 7500m, 10000m });

            migrationBuilder.UpdateData(
                table: "Crops",
                keyColumn: "Id",
                keyValue: 18,
                columns: new[] { "LikeabilityModifier", "ProductPricePerTonMdl", "SeedPricePerHectareMdl" },
                values: new object[] { 1.1000000000000001, 12000m, 15000m });

            migrationBuilder.UpdateData(
                table: "Crops",
                keyColumn: "Id",
                keyValue: 19,
                columns: new[] { "LikeabilityModifier", "ProductPricePerTonMdl", "SeedPricePerHectareMdl" },
                values: new object[] { 0.90000000000000002, 3500m, 5000m });

            migrationBuilder.UpdateData(
                table: "Crops",
                keyColumn: "Id",
                keyValue: 20,
                columns: new[] { "LikeabilityModifier", "ProductPricePerTonMdl", "SeedPricePerHectareMdl" },
                values: new object[] { 1.0, 4000m, 4000m });

            migrationBuilder.UpdateData(
                table: "Crops",
                keyColumn: "Id",
                keyValue: 21,
                columns: new[] { "LikeabilityModifier", "ProductPricePerTonMdl", "SeedPricePerHectareMdl" },
                values: new object[] { 1.1000000000000001, 5500m, 6000m });

            migrationBuilder.UpdateData(
                table: "Crops",
                keyColumn: "Id",
                keyValue: 22,
                columns: new[] { "LikeabilityModifier", "ProductPricePerTonMdl", "SeedPricePerHectareMdl" },
                values: new object[] { 0.80000000000000004, 3500m, 3000m });

            migrationBuilder.UpdateData(
                table: "Crops",
                keyColumn: "Id",
                keyValue: 23,
                columns: new[] { "LikeabilityModifier", "ProductPricePerTonMdl", "SeedPricePerHectareMdl" },
                values: new object[] { 0.59999999999999998, 2000m, 2500m });

            migrationBuilder.UpdateData(
                table: "Crops",
                keyColumn: "Id",
                keyValue: 24,
                columns: new[] { "LikeabilityModifier", "ProductPricePerTonMdl", "SeedPricePerHectareMdl" },
                values: new object[] { 0.5, 1800m, 2200m });

            migrationBuilder.UpdateData(
                table: "Crops",
                keyColumn: "Id",
                keyValue: 25,
                columns: new[] { "LikeabilityModifier", "ProductPricePerTonMdl", "SeedPricePerHectareMdl" },
                values: new object[] { 0.40000000000000002, 9000m, 1500m });

            migrationBuilder.UpdateData(
                table: "Crops",
                keyColumn: "Id",
                keyValue: 26,
                columns: new[] { "LikeabilityModifier", "ProductPricePerTonMdl", "SeedPricePerHectareMdl" },
                values: new object[] { 0.40000000000000002, 10000m, 2000m });

            migrationBuilder.UpdateData(
                table: "Crops",
                keyColumn: "Id",
                keyValue: 27,
                columns: new[] { "LikeabilityModifier", "ProductPricePerTonMdl", "SeedPricePerHectareMdl" },
                values: new object[] { 1.0, 7000m, 8000m });

            migrationBuilder.UpdateData(
                table: "Crops",
                keyColumn: "Id",
                keyValue: 28,
                columns: new[] { "LikeabilityModifier", "ProductPricePerTonMdl", "SeedPricePerHectareMdl" },
                values: new object[] { 1.1000000000000001, 35000m, 12000m });

            migrationBuilder.UpdateData(
                table: "Crops",
                keyColumn: "Id",
                keyValue: 29,
                columns: new[] { "LikeabilityModifier", "ProductPricePerTonMdl", "SeedPricePerHectareMdl" },
                values: new object[] { 1.2, 25000m, 20000m });

            migrationBuilder.UpdateData(
                table: "Crops",
                keyColumn: "Id",
                keyValue: 30,
                columns: new[] { "LikeabilityModifier", "ProductPricePerTonMdl", "SeedPricePerHectareMdl" },
                values: new object[] { 1.5, 80000m, 80000m });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("00000000-0000-0000-0000-000000000001"),
                column: "PasswordHash",
                value: "$2a$12$ztWt40xVovzGbhe1dda/k.46LlUuP7uYkrtN0dGxzZn2tVCu0q/V6");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Crops",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "LikeabilityModifier", "ProductPricePerTonMdl", "SeedPricePerHectareMdl" },
                values: new object[] { 0.0, 0m, 0m });

            migrationBuilder.UpdateData(
                table: "Crops",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "LikeabilityModifier", "ProductPricePerTonMdl", "SeedPricePerHectareMdl" },
                values: new object[] { 0.0, 0m, 0m });

            migrationBuilder.UpdateData(
                table: "Crops",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "LikeabilityModifier", "ProductPricePerTonMdl", "SeedPricePerHectareMdl" },
                values: new object[] { 0.0, 0m, 0m });

            migrationBuilder.UpdateData(
                table: "Crops",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "LikeabilityModifier", "ProductPricePerTonMdl", "SeedPricePerHectareMdl" },
                values: new object[] { 0.0, 0m, 0m });

            migrationBuilder.UpdateData(
                table: "Crops",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "LikeabilityModifier", "ProductPricePerTonMdl", "SeedPricePerHectareMdl" },
                values: new object[] { 0.0, 0m, 0m });

            migrationBuilder.UpdateData(
                table: "Crops",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "LikeabilityModifier", "ProductPricePerTonMdl", "SeedPricePerHectareMdl" },
                values: new object[] { 0.0, 0m, 0m });

            migrationBuilder.UpdateData(
                table: "Crops",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "LikeabilityModifier", "ProductPricePerTonMdl", "SeedPricePerHectareMdl" },
                values: new object[] { 0.0, 0m, 0m });

            migrationBuilder.UpdateData(
                table: "Crops",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "LikeabilityModifier", "ProductPricePerTonMdl", "SeedPricePerHectareMdl" },
                values: new object[] { 0.0, 0m, 0m });

            migrationBuilder.UpdateData(
                table: "Crops",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "LikeabilityModifier", "ProductPricePerTonMdl", "SeedPricePerHectareMdl" },
                values: new object[] { 0.0, 0m, 0m });

            migrationBuilder.UpdateData(
                table: "Crops",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "LikeabilityModifier", "ProductPricePerTonMdl", "SeedPricePerHectareMdl" },
                values: new object[] { 0.0, 0m, 0m });

            migrationBuilder.UpdateData(
                table: "Crops",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "LikeabilityModifier", "ProductPricePerTonMdl", "SeedPricePerHectareMdl" },
                values: new object[] { 0.0, 0m, 0m });

            migrationBuilder.UpdateData(
                table: "Crops",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "LikeabilityModifier", "ProductPricePerTonMdl", "SeedPricePerHectareMdl" },
                values: new object[] { 0.0, 0m, 0m });

            migrationBuilder.UpdateData(
                table: "Crops",
                keyColumn: "Id",
                keyValue: 13,
                columns: new[] { "LikeabilityModifier", "ProductPricePerTonMdl", "SeedPricePerHectareMdl" },
                values: new object[] { 0.0, 0m, 0m });

            migrationBuilder.UpdateData(
                table: "Crops",
                keyColumn: "Id",
                keyValue: 14,
                columns: new[] { "LikeabilityModifier", "ProductPricePerTonMdl", "SeedPricePerHectareMdl" },
                values: new object[] { 0.0, 0m, 0m });

            migrationBuilder.UpdateData(
                table: "Crops",
                keyColumn: "Id",
                keyValue: 15,
                columns: new[] { "LikeabilityModifier", "ProductPricePerTonMdl", "SeedPricePerHectareMdl" },
                values: new object[] { 0.0, 0m, 0m });

            migrationBuilder.UpdateData(
                table: "Crops",
                keyColumn: "Id",
                keyValue: 16,
                columns: new[] { "LikeabilityModifier", "ProductPricePerTonMdl", "SeedPricePerHectareMdl" },
                values: new object[] { 0.0, 0m, 0m });

            migrationBuilder.UpdateData(
                table: "Crops",
                keyColumn: "Id",
                keyValue: 17,
                columns: new[] { "LikeabilityModifier", "ProductPricePerTonMdl", "SeedPricePerHectareMdl" },
                values: new object[] { 0.0, 0m, 0m });

            migrationBuilder.UpdateData(
                table: "Crops",
                keyColumn: "Id",
                keyValue: 18,
                columns: new[] { "LikeabilityModifier", "ProductPricePerTonMdl", "SeedPricePerHectareMdl" },
                values: new object[] { 0.0, 0m, 0m });

            migrationBuilder.UpdateData(
                table: "Crops",
                keyColumn: "Id",
                keyValue: 19,
                columns: new[] { "LikeabilityModifier", "ProductPricePerTonMdl", "SeedPricePerHectareMdl" },
                values: new object[] { 0.0, 0m, 0m });

            migrationBuilder.UpdateData(
                table: "Crops",
                keyColumn: "Id",
                keyValue: 20,
                columns: new[] { "LikeabilityModifier", "ProductPricePerTonMdl", "SeedPricePerHectareMdl" },
                values: new object[] { 0.0, 0m, 0m });

            migrationBuilder.UpdateData(
                table: "Crops",
                keyColumn: "Id",
                keyValue: 21,
                columns: new[] { "LikeabilityModifier", "ProductPricePerTonMdl", "SeedPricePerHectareMdl" },
                values: new object[] { 0.0, 0m, 0m });

            migrationBuilder.UpdateData(
                table: "Crops",
                keyColumn: "Id",
                keyValue: 22,
                columns: new[] { "LikeabilityModifier", "ProductPricePerTonMdl", "SeedPricePerHectareMdl" },
                values: new object[] { 0.0, 0m, 0m });

            migrationBuilder.UpdateData(
                table: "Crops",
                keyColumn: "Id",
                keyValue: 23,
                columns: new[] { "LikeabilityModifier", "ProductPricePerTonMdl", "SeedPricePerHectareMdl" },
                values: new object[] { 0.0, 0m, 0m });

            migrationBuilder.UpdateData(
                table: "Crops",
                keyColumn: "Id",
                keyValue: 24,
                columns: new[] { "LikeabilityModifier", "ProductPricePerTonMdl", "SeedPricePerHectareMdl" },
                values: new object[] { 0.0, 0m, 0m });

            migrationBuilder.UpdateData(
                table: "Crops",
                keyColumn: "Id",
                keyValue: 25,
                columns: new[] { "LikeabilityModifier", "ProductPricePerTonMdl", "SeedPricePerHectareMdl" },
                values: new object[] { 0.0, 0m, 0m });

            migrationBuilder.UpdateData(
                table: "Crops",
                keyColumn: "Id",
                keyValue: 26,
                columns: new[] { "LikeabilityModifier", "ProductPricePerTonMdl", "SeedPricePerHectareMdl" },
                values: new object[] { 0.0, 0m, 0m });

            migrationBuilder.UpdateData(
                table: "Crops",
                keyColumn: "Id",
                keyValue: 27,
                columns: new[] { "LikeabilityModifier", "ProductPricePerTonMdl", "SeedPricePerHectareMdl" },
                values: new object[] { 0.0, 0m, 0m });

            migrationBuilder.UpdateData(
                table: "Crops",
                keyColumn: "Id",
                keyValue: 28,
                columns: new[] { "LikeabilityModifier", "ProductPricePerTonMdl", "SeedPricePerHectareMdl" },
                values: new object[] { 0.0, 0m, 0m });

            migrationBuilder.UpdateData(
                table: "Crops",
                keyColumn: "Id",
                keyValue: 29,
                columns: new[] { "LikeabilityModifier", "ProductPricePerTonMdl", "SeedPricePerHectareMdl" },
                values: new object[] { 0.0, 0m, 0m });

            migrationBuilder.UpdateData(
                table: "Crops",
                keyColumn: "Id",
                keyValue: 30,
                columns: new[] { "LikeabilityModifier", "ProductPricePerTonMdl", "SeedPricePerHectareMdl" },
                values: new object[] { 0.0, 0m, 0m });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("00000000-0000-0000-0000-000000000001"),
                column: "PasswordHash",
                value: "$2a$12$0yHvrShqoBGxlPEk1QPwIO3VQoM17moNxl.363h1RklLlNFfV/T6i");
        }
    }
}
