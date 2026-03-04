using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace AgriSense.API.Migrations
{
    /// <inheritdoc />
    public partial class SeedLocalitiesCulturesAndCrops : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Crops",
                columns: new[] { "Id", "AvgYieldPerHa", "MaxTemperature", "MinTemperature", "Name", "OptimalSoilType", "SuitableSeasonId", "SeedPricePerHectareMdl", "ProductPricePerTonMdl", "LikeabilityModifier" },
                values: new object[,]
                {
                    { 1, 4.5, 25.0, 5.0, "Wheat", 1, 1, 1200m, 6500m, 0.6 },
                    { 2, 4.0, 24.0, 6.0, "Barley", 1, 1, 1100m, 6000m, 0.55 },
                    { 3, 6.5, 30.0, 10.0, "Corn", 1, 1, 1500m, 7000m, 0.7 },
                    { 4, 3.0, 30.0, 8.0, "Sunflower", 4, 1, 1800m, 8500m, 0.85 },
                    { 5, 3.2000000000000002, 25.0, 5.0, "Rapeseed", 4, 1, 1600m, 8000m, 0.5 },
                    { 6, 2.7999999999999998, 28.0, 10.0, "Soybean", 4, 1, 1400m, 7500m, 0.45 },
                    { 7, 2.5, 22.0, 5.0, "Peas", 4, 1, 1300m, 7000m, 0.65 },
                    { 8, 40.0, 25.0, 6.0, "Sugar Beet", 1, 1, 2000m, 3500m, 0.5 },
                    { 9, 25.0, 22.0, 7.0, "Potato", 4, 1, 2500m, 4000m, 0.75 },
                    { 10, 30.0, 24.0, 5.0, "Carrot", 4, 1, 1800m, 5500m, 0.8 },
                    { 11, 20.0, 30.0, -20.0, "Apple", 4, 3, 3000m, 9000m, 0.95 },
                    { 12, 15.0, 32.0, -18.0, "Plum", 4, 3, 2800m, 8500m, 0.9 },
                    { 13, 12.0, 30.0, -15.0, "Cherry", 4, 3, 3200m, 12000m, 0.98 },
                    { 14, 18.0, 28.0, 8.0, "Strawberry", 4, 1, 4000m, 15000m, 0.92 },
                    { 15, 10.0, 26.0, 5.0, "Raspberry", 4, 1, 3500m, 14000m, 0.88 },
                    { 16, 35.0, 30.0, 12.0, "Tomato", 4, 1, 3500m, 6000m, 0.85 },
                    { 17, 28.0, 30.0, 14.0, "Cucumber", 4, 1, 3200m, 5500m, 0.78 },
                    { 18, 25.0, 32.0, 15.0, "Pepper", 4, 1, 3800m, 10000m, 0.82 },
                    { 19, 40.0, 22.0, 5.0, "Cabbage", 4, 1, 2000m, 3500m, 0.7 },
                    { 20, 30.0, 35.0, 18.0, "Watermelon", 4, 1, 2200m, 4500m, 0.88 },
                    { 21, 22.0, 34.0, 18.0, "Melon", 4, 1, 2400m, 5500m, 0.9 },
                    { 22, 25.0, 30.0, 15.0, "Pumpkin", 4, 1, 2000m, 3800m, 0.75 },
                    { 23, 8.0, 28.0, 5.0, "Alfalfa", 1, 1, 1200m, 2000m, 0.4 },
                    { 24, 7.0, 25.0, 6.0, "Clover", 4, 1, 1100m, 2200m, 0.45 },
                    { 25, 2.0, 25.0, 8.0, "Flax", 4, 1, 1400m, 8000m, 0.55 },
                    { 26, 2.5, 30.0, 10.0, "Hemp", 4, 1, 1300m, 7500m, 0.5 },
                    { 27, 20.0, 25.0, 8.0, "Onion", 4, 1, 2200m, 4500m, 0.7 },
                    { 28, 10.0, 24.0, 5.0, "Garlic", 4, 1, 3000m, 12000m, 0.68 },
                    { 29, 8.0, 28.0, -15.0, "Currant", 4, 3, 2600m, 13000m, 0.86 },
                    { 30, 7.0, 26.0, -20.0, "Blueberry", 4, 3, 3200m, 16000m, 0.94 }
                });

            migrationBuilder.InsertData(
                table: "Cultures",
                columns: new[] { "Id", "Description", "Name" },
                values: new object[,]
                {
                    { 1, "Grain crops such as wheat, barley, rye, and corn cultivated for food and feed.", "Cereals" },
                    { 2, "Crops grown for vegetable oil production, including sunflower and rapeseed.", "Oilseeds" },
                    { 3, "Protein-rich crops such as peas, beans, lentils, and soybeans.", "Legumes" },
                    { 4, "Crops used for industrial processing, such as sugar beet and tobacco.", "Industrial Crops" },
                    { 5, "Field-grown vegetables including tomatoes, peppers, cabbage, and onions.", "Vegetables (Open Field)" },
                    { 6, "Protected cultivation of vegetables under greenhouse conditions.", "Vegetables (Greenhouse)" },
                    { 7, "Tree-grown fruits such as apples, pears, plums, and cherries.", "Fruits (Orchards)" },
                    { 8, "Small fruit crops such as strawberries, raspberries, currants, and blueberries.", "Berry Crops" },
                    { 9, "Crops with edible roots such as carrots, beets, and radishes.", "Root Crops" },
                    { 10, "Crops producing underground tubers, primarily potatoes.", "Tuber Crops" },
                    { 11, "Warm-season crops such as melons, watermelons, pumpkins, and squash.", "Melons and Gourds" },
                    { 12, "Crops cultivated for animal feed, including alfalfa and clover.", "Fodder Crops" },
                    { 13, "Long-term grass crops used for hay and pasture.", "Perennial Grasses" },
                    { 14, "Aromatic and medicinal plants cultivated for culinary and industrial use.", "Spices and Herbs" },
                    { 15, "Crops grown for fiber production, such as flax and hemp.", "Technical Fiber Crops" }
                });

            migrationBuilder.InsertData(
                table: "Localities",
                columns: new[] { "Id", "AverageSoilFertility", "Latitude", "Longitude", "Name", "Region" },
                values: new object[,]
                {
                    { 1, 0.71999999999999997, 47.0105, 28.863800000000001, "Chișinău", "Center" },
                    { 2, 0.75, 47.753900000000002, 27.918900000000001, "Bălți", "North" },
                    { 3, 0.78000000000000003, 46.831600000000002, 29.477699999999999, "Bender (Tighina)", "South" },
                    { 4, 0.81000000000000005, 46.294600000000003, 28.656500000000001, "Comrat", "South" },
                    { 5, 0.80000000000000004, 46.840299999999999, 29.6433, "Tiraspol", "South" },
                    { 6, 0.82999999999999996, 45.907200000000003, 28.194400000000002, "Cahul", "South" },
                    { 7, 0.77000000000000002, 47.210299999999997, 27.8005, "Ungheni", "Center" },
                    { 8, 0.73999999999999999, 48.155000000000001, 28.297000000000001, "Soroca", "North" },
                    { 9, 0.79000000000000004, 47.384500000000003, 28.8247, "Orhei", "Center" },
                    { 10, 0.72999999999999998, 48.168900000000001, 27.3034, "Edineț", "North" },
                    { 11, 0.76000000000000001, 46.830500000000001, 28.590599999999998, "Hîncești", "Center" },
                    { 12, 0.73999999999999999, 47.142200000000003, 28.607700000000001, "Strășeni", "Center" },
                    { 13, 0.81999999999999995, 46.636699999999998, 29.411100000000001, "Căușeni", "South" }
                });

            migrationBuilder.UpdateData(
                table: "Seasons",
                keyColumn: "Id",
                keyValue: 0,
                column: "Name",
                value: "Winter");

            migrationBuilder.UpdateData(
                table: "Seasons",
                keyColumn: "Id",
                keyValue: 1,
                column: "Name",
                value: "Spring");

            migrationBuilder.UpdateData(
                table: "Seasons",
                keyColumn: "Id",
                keyValue: 2,
                column: "Name",
                value: "Summer");

            migrationBuilder.UpdateData(
                table: "Seasons",
                keyColumn: "Id",
                keyValue: 3,
                column: "Name",
                value: "Autumn");

            migrationBuilder.InsertData(
                table: "CropCultures",
                columns: new[] { "CropsId", "CulturesId" },
                values: new object[,]
                {
                    { 1, 1 },
                    { 2, 1 },
                    { 3, 1 },
                    { 4, 2 },
                    { 5, 2 },
                    { 6, 3 },
                    { 7, 3 },
                    { 8, 4 },
                    { 8, 9 },
                    { 9, 10 },
                    { 10, 9 },
                    { 11, 7 },
                    { 12, 7 },
                    { 13, 7 },
                    { 14, 8 },
                    { 15, 8 },
                    { 16, 5 },
                    { 17, 5 },
                    { 18, 5 },
                    { 19, 5 },
                    { 20, 11 },
                    { 21, 11 },
                    { 22, 11 },
                    { 23, 12 },
                    { 24, 12 },
                    { 24, 13 },
                    { 25, 15 },
                    { 26, 15 },
                    { 27, 5 },
                    { 28, 5 },
                    { 29, 8 },
                    { 30, 8 }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "CropCultures",
                keyColumns: new[] { "CropsId", "CulturesId" },
                keyValues: new object[] { 1, 1 });

            migrationBuilder.DeleteData(
                table: "CropCultures",
                keyColumns: new[] { "CropsId", "CulturesId" },
                keyValues: new object[] { 2, 1 });

            migrationBuilder.DeleteData(
                table: "CropCultures",
                keyColumns: new[] { "CropsId", "CulturesId" },
                keyValues: new object[] { 3, 1 });

            migrationBuilder.DeleteData(
                table: "CropCultures",
                keyColumns: new[] { "CropsId", "CulturesId" },
                keyValues: new object[] { 4, 2 });

            migrationBuilder.DeleteData(
                table: "CropCultures",
                keyColumns: new[] { "CropsId", "CulturesId" },
                keyValues: new object[] { 5, 2 });

            migrationBuilder.DeleteData(
                table: "CropCultures",
                keyColumns: new[] { "CropsId", "CulturesId" },
                keyValues: new object[] { 6, 3 });

            migrationBuilder.DeleteData(
                table: "CropCultures",
                keyColumns: new[] { "CropsId", "CulturesId" },
                keyValues: new object[] { 7, 3 });

            migrationBuilder.DeleteData(
                table: "CropCultures",
                keyColumns: new[] { "CropsId", "CulturesId" },
                keyValues: new object[] { 8, 4 });

            migrationBuilder.DeleteData(
                table: "CropCultures",
                keyColumns: new[] { "CropsId", "CulturesId" },
                keyValues: new object[] { 8, 9 });

            migrationBuilder.DeleteData(
                table: "CropCultures",
                keyColumns: new[] { "CropsId", "CulturesId" },
                keyValues: new object[] { 9, 10 });

            migrationBuilder.DeleteData(
                table: "CropCultures",
                keyColumns: new[] { "CropsId", "CulturesId" },
                keyValues: new object[] { 10, 9 });

            migrationBuilder.DeleteData(
                table: "CropCultures",
                keyColumns: new[] { "CropsId", "CulturesId" },
                keyValues: new object[] { 11, 7 });

            migrationBuilder.DeleteData(
                table: "CropCultures",
                keyColumns: new[] { "CropsId", "CulturesId" },
                keyValues: new object[] { 12, 7 });

            migrationBuilder.DeleteData(
                table: "CropCultures",
                keyColumns: new[] { "CropsId", "CulturesId" },
                keyValues: new object[] { 13, 7 });

            migrationBuilder.DeleteData(
                table: "CropCultures",
                keyColumns: new[] { "CropsId", "CulturesId" },
                keyValues: new object[] { 14, 8 });

            migrationBuilder.DeleteData(
                table: "CropCultures",
                keyColumns: new[] { "CropsId", "CulturesId" },
                keyValues: new object[] { 15, 8 });

            migrationBuilder.DeleteData(
                table: "CropCultures",
                keyColumns: new[] { "CropsId", "CulturesId" },
                keyValues: new object[] { 16, 5 });

            migrationBuilder.DeleteData(
                table: "CropCultures",
                keyColumns: new[] { "CropsId", "CulturesId" },
                keyValues: new object[] { 17, 5 });

            migrationBuilder.DeleteData(
                table: "CropCultures",
                keyColumns: new[] { "CropsId", "CulturesId" },
                keyValues: new object[] { 18, 5 });

            migrationBuilder.DeleteData(
                table: "CropCultures",
                keyColumns: new[] { "CropsId", "CulturesId" },
                keyValues: new object[] { 19, 5 });

            migrationBuilder.DeleteData(
                table: "CropCultures",
                keyColumns: new[] { "CropsId", "CulturesId" },
                keyValues: new object[] { 20, 11 });

            migrationBuilder.DeleteData(
                table: "CropCultures",
                keyColumns: new[] { "CropsId", "CulturesId" },
                keyValues: new object[] { 21, 11 });

            migrationBuilder.DeleteData(
                table: "CropCultures",
                keyColumns: new[] { "CropsId", "CulturesId" },
                keyValues: new object[] { 22, 11 });

            migrationBuilder.DeleteData(
                table: "CropCultures",
                keyColumns: new[] { "CropsId", "CulturesId" },
                keyValues: new object[] { 23, 12 });

            migrationBuilder.DeleteData(
                table: "CropCultures",
                keyColumns: new[] { "CropsId", "CulturesId" },
                keyValues: new object[] { 24, 12 });

            migrationBuilder.DeleteData(
                table: "CropCultures",
                keyColumns: new[] { "CropsId", "CulturesId" },
                keyValues: new object[] { 24, 13 });

            migrationBuilder.DeleteData(
                table: "CropCultures",
                keyColumns: new[] { "CropsId", "CulturesId" },
                keyValues: new object[] { 25, 15 });

            migrationBuilder.DeleteData(
                table: "CropCultures",
                keyColumns: new[] { "CropsId", "CulturesId" },
                keyValues: new object[] { 26, 15 });

            migrationBuilder.DeleteData(
                table: "CropCultures",
                keyColumns: new[] { "CropsId", "CulturesId" },
                keyValues: new object[] { 27, 5 });

            migrationBuilder.DeleteData(
                table: "CropCultures",
                keyColumns: new[] { "CropsId", "CulturesId" },
                keyValues: new object[] { 28, 5 });

            migrationBuilder.DeleteData(
                table: "CropCultures",
                keyColumns: new[] { "CropsId", "CulturesId" },
                keyValues: new object[] { 29, 8 });

            migrationBuilder.DeleteData(
                table: "CropCultures",
                keyColumns: new[] { "CropsId", "CulturesId" },
                keyValues: new object[] { 30, 8 });

            migrationBuilder.DeleteData(
                table: "Cultures",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Cultures",
                keyColumn: "Id",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "Localities",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Localities",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Localities",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Localities",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Localities",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Localities",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Localities",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Localities",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Localities",
                keyColumn: "Id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "Localities",
                keyColumn: "Id",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "Localities",
                keyColumn: "Id",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "Localities",
                keyColumn: "Id",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "Localities",
                keyColumn: "Id",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "Crops",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Crops",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Crops",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Crops",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Crops",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Crops",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Crops",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Crops",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Crops",
                keyColumn: "Id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "Crops",
                keyColumn: "Id",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "Crops",
                keyColumn: "Id",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "Crops",
                keyColumn: "Id",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "Crops",
                keyColumn: "Id",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "Crops",
                keyColumn: "Id",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "Crops",
                keyColumn: "Id",
                keyValue: 15);

            migrationBuilder.DeleteData(
                table: "Crops",
                keyColumn: "Id",
                keyValue: 16);

            migrationBuilder.DeleteData(
                table: "Crops",
                keyColumn: "Id",
                keyValue: 17);

            migrationBuilder.DeleteData(
                table: "Crops",
                keyColumn: "Id",
                keyValue: 18);

            migrationBuilder.DeleteData(
                table: "Crops",
                keyColumn: "Id",
                keyValue: 19);

            migrationBuilder.DeleteData(
                table: "Crops",
                keyColumn: "Id",
                keyValue: 20);

            migrationBuilder.DeleteData(
                table: "Crops",
                keyColumn: "Id",
                keyValue: 21);

            migrationBuilder.DeleteData(
                table: "Crops",
                keyColumn: "Id",
                keyValue: 22);

            migrationBuilder.DeleteData(
                table: "Crops",
                keyColumn: "Id",
                keyValue: 23);

            migrationBuilder.DeleteData(
                table: "Crops",
                keyColumn: "Id",
                keyValue: 24);

            migrationBuilder.DeleteData(
                table: "Crops",
                keyColumn: "Id",
                keyValue: 25);

            migrationBuilder.DeleteData(
                table: "Crops",
                keyColumn: "Id",
                keyValue: 26);

            migrationBuilder.DeleteData(
                table: "Crops",
                keyColumn: "Id",
                keyValue: 27);

            migrationBuilder.DeleteData(
                table: "Crops",
                keyColumn: "Id",
                keyValue: 28);

            migrationBuilder.DeleteData(
                table: "Crops",
                keyColumn: "Id",
                keyValue: 29);

            migrationBuilder.DeleteData(
                table: "Crops",
                keyColumn: "Id",
                keyValue: 30);

            migrationBuilder.DeleteData(
                table: "Cultures",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Cultures",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Cultures",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Cultures",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Cultures",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Cultures",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Cultures",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Cultures",
                keyColumn: "Id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "Cultures",
                keyColumn: "Id",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "Cultures",
                keyColumn: "Id",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "Cultures",
                keyColumn: "Id",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "Cultures",
                keyColumn: "Id",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "Cultures",
                keyColumn: "Id",
                keyValue: 15);

            migrationBuilder.UpdateData(
                table: "Seasons",
                keyColumn: "Id",
                keyValue: 0,
                column: "Name",
                value: "Зима");

            migrationBuilder.UpdateData(
                table: "Seasons",
                keyColumn: "Id",
                keyValue: 1,
                column: "Name",
                value: "Весна");

            migrationBuilder.UpdateData(
                table: "Seasons",
                keyColumn: "Id",
                keyValue: 2,
                column: "Name",
                value: "Лето");

            migrationBuilder.UpdateData(
                table: "Seasons",
                keyColumn: "Id",
                keyValue: 3,
                column: "Name",
                value: "Осень");
        }
    }
}
