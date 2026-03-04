using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AgriSense.API.Migrations
{
    /// <inheritdoc />
    public partial class CropExtension : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<double>(
                name: "LikeabilityModifier",
                table: "Crops",
                type: "float",
                nullable: false,
                defaultValue: 0.0);

            migrationBuilder.AddColumn<decimal>(
                name: "ProductPricePerTonMdl",
                table: "Crops",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "SeedPricePerHectareMdl",
                table: "Crops",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.UpdateData(
                table: "Crops",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "LikeabilityModifier", "ProductPricePerTonMdl", "SeedPricePerHectareMdl" },
                values: new object[] { 0.6, 6500m, 1200m });

            migrationBuilder.UpdateData(
                table: "Crops",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "LikeabilityModifier", "ProductPricePerTonMdl", "SeedPricePerHectareMdl" },
                values: new object[] { 0.55, 6000m, 1100m });

            migrationBuilder.UpdateData(
                table: "Crops",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "LikeabilityModifier", "ProductPricePerTonMdl", "SeedPricePerHectareMdl" },
                values: new object[] { 0.7, 7000m, 1500m });

            migrationBuilder.UpdateData(
                table: "Crops",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "LikeabilityModifier", "ProductPricePerTonMdl", "SeedPricePerHectareMdl" },
                values: new object[] { 0.85, 8500m, 1800m });

            migrationBuilder.UpdateData(
                table: "Crops",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "LikeabilityModifier", "ProductPricePerTonMdl", "SeedPricePerHectareMdl" },
                values: new object[] { 0.5, 8000m, 1600m });

            migrationBuilder.UpdateData(
                table: "Crops",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "LikeabilityModifier", "ProductPricePerTonMdl", "SeedPricePerHectareMdl" },
                values: new object[] { 0.45, 7500m, 1400m });

            migrationBuilder.UpdateData(
                table: "Crops",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "LikeabilityModifier", "ProductPricePerTonMdl", "SeedPricePerHectareMdl" },
                values: new object[] { 0.65, 7000m, 1300m });

            migrationBuilder.UpdateData(
                table: "Crops",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "LikeabilityModifier", "ProductPricePerTonMdl", "SeedPricePerHectareMdl" },
                values: new object[] { 0.5, 3500m, 2000m });

            migrationBuilder.UpdateData(
                table: "Crops",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "LikeabilityModifier", "ProductPricePerTonMdl", "SeedPricePerHectareMdl" },
                values: new object[] { 0.75, 4000m, 2500m });

            migrationBuilder.UpdateData(
                table: "Crops",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "LikeabilityModifier", "ProductPricePerTonMdl", "SeedPricePerHectareMdl" },
                values: new object[] { 0.8, 5500m, 1800m });

            migrationBuilder.UpdateData(
                table: "Crops",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "LikeabilityModifier", "ProductPricePerTonMdl", "SeedPricePerHectareMdl" },
                values: new object[] { 0.95, 9000m, 3000m });

            migrationBuilder.UpdateData(
                table: "Crops",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "LikeabilityModifier", "ProductPricePerTonMdl", "SeedPricePerHectareMdl" },
                values: new object[] { 0.9, 8500m, 2800m });

            migrationBuilder.UpdateData(
                table: "Crops",
                keyColumn: "Id",
                keyValue: 13,
                columns: new[] { "LikeabilityModifier", "ProductPricePerTonMdl", "SeedPricePerHectareMdl" },
                values: new object[] { 0.98, 12000m, 3200m });

            migrationBuilder.UpdateData(
                table: "Crops",
                keyColumn: "Id",
                keyValue: 14,
                columns: new[] { "LikeabilityModifier", "ProductPricePerTonMdl", "SeedPricePerHectareMdl" },
                values: new object[] { 0.92, 15000m, 4000m });

            migrationBuilder.UpdateData(
                table: "Crops",
                keyColumn: "Id",
                keyValue: 15,
                columns: new[] { "LikeabilityModifier", "ProductPricePerTonMdl", "SeedPricePerHectareMdl" },
                values: new object[] { 0.88, 14000m, 3500m });

            migrationBuilder.UpdateData(
                table: "Crops",
                keyColumn: "Id",
                keyValue: 16,
                columns: new[] { "LikeabilityModifier", "ProductPricePerTonMdl", "SeedPricePerHectareMdl" },
                values: new object[] { 0.85, 6000m, 3500m });

            migrationBuilder.UpdateData(
                table: "Crops",
                keyColumn: "Id",
                keyValue: 17,
                columns: new[] { "LikeabilityModifier", "ProductPricePerTonMdl", "SeedPricePerHectareMdl" },
                values: new object[] { 0.78, 5500m, 3200m });

            migrationBuilder.UpdateData(
                table: "Crops",
                keyColumn: "Id",
                keyValue: 18,
                columns: new[] { "LikeabilityModifier", "ProductPricePerTonMdl", "SeedPricePerHectareMdl" },
                values: new object[] { 0.82, 10000m, 3800m });

            migrationBuilder.UpdateData(
                table: "Crops",
                keyColumn: "Id",
                keyValue: 19,
                columns: new[] { "LikeabilityModifier", "ProductPricePerTonMdl", "SeedPricePerHectareMdl" },
                values: new object[] { 0.7, 3500m, 2000m });

            migrationBuilder.UpdateData(
                table: "Crops",
                keyColumn: "Id",
                keyValue: 20,
                columns: new[] { "LikeabilityModifier", "ProductPricePerTonMdl", "SeedPricePerHectareMdl" },
                values: new object[] { 0.88, 4500m, 2200m });

            migrationBuilder.UpdateData(
                table: "Crops",
                keyColumn: "Id",
                keyValue: 21,
                columns: new[] { "LikeabilityModifier", "ProductPricePerTonMdl", "SeedPricePerHectareMdl" },
                values: new object[] { 0.9, 5500m, 2400m });

            migrationBuilder.UpdateData(
                table: "Crops",
                keyColumn: "Id",
                keyValue: 22,
                columns: new[] { "LikeabilityModifier", "ProductPricePerTonMdl", "SeedPricePerHectareMdl" },
                values: new object[] { 0.75, 3800m, 2000m });

            migrationBuilder.UpdateData(
                table: "Crops",
                keyColumn: "Id",
                keyValue: 23,
                columns: new[] { "LikeabilityModifier", "ProductPricePerTonMdl", "SeedPricePerHectareMdl" },
                values: new object[] { 0.4, 2000m, 1200m });

            migrationBuilder.UpdateData(
                table: "Crops",
                keyColumn: "Id",
                keyValue: 24,
                columns: new[] { "LikeabilityModifier", "ProductPricePerTonMdl", "SeedPricePerHectareMdl" },
                values: new object[] { 0.45, 2200m, 1100m });

            migrationBuilder.UpdateData(
                table: "Crops",
                keyColumn: "Id",
                keyValue: 25,
                columns: new[] { "LikeabilityModifier", "ProductPricePerTonMdl", "SeedPricePerHectareMdl" },
                values: new object[] { 0.55, 8000m, 1400m });

            migrationBuilder.UpdateData(
                table: "Crops",
                keyColumn: "Id",
                keyValue: 26,
                columns: new[] { "LikeabilityModifier", "ProductPricePerTonMdl", "SeedPricePerHectareMdl" },
                values: new object[] { 0.5, 7500m, 1300m });

            migrationBuilder.UpdateData(
                table: "Crops",
                keyColumn: "Id",
                keyValue: 27,
                columns: new[] { "LikeabilityModifier", "ProductPricePerTonMdl", "SeedPricePerHectareMdl" },
                values: new object[] { 0.7, 4500m, 2200m });

            migrationBuilder.UpdateData(
                table: "Crops",
                keyColumn: "Id",
                keyValue: 28,
                columns: new[] { "LikeabilityModifier", "ProductPricePerTonMdl", "SeedPricePerHectareMdl" },
                values: new object[] { 0.68, 12000m, 3000m });

            migrationBuilder.UpdateData(
                table: "Crops",
                keyColumn: "Id",
                keyValue: 29,
                columns: new[] { "LikeabilityModifier", "ProductPricePerTonMdl", "SeedPricePerHectareMdl" },
                values: new object[] { 0.86, 13000m, 2600m });

            migrationBuilder.UpdateData(
                table: "Crops",
                keyColumn: "Id",
                keyValue: 30,
                columns: new[] { "LikeabilityModifier", "ProductPricePerTonMdl", "SeedPricePerHectareMdl" },
                values: new object[] { 0.94, 16000m, 3200m });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "LikeabilityModifier",
                table: "Crops");

            migrationBuilder.DropColumn(
                name: "ProductPricePerTonMdl",
                table: "Crops");

            migrationBuilder.DropColumn(
                name: "SeedPricePerHectareMdl",
                table: "Crops");
        }
    }
}
