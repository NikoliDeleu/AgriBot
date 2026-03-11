using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace AgriBot.API.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Cultures",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Cultures", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Localities",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    Region = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    Latitude = table.Column<double>(type: "float", nullable: false),
                    Longitude = table.Column<double>(type: "float", nullable: false),
                    AverageSoilFertility = table.Column<double>(type: "float", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Localities", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Seasons",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    AverageTemperature = table.Column<double>(type: "float", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Seasons", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Users",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Email = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    PasswordHash = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Role = table.Column<int>(type: "int", nullable: false),
                    IsSubscribedToNotifications = table.Column<bool>(type: "bit", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Users", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Crops",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    OptimalSoilType = table.Column<int>(type: "int", nullable: false),
                    MinTemperature = table.Column<double>(type: "float", nullable: false),
                    MaxTemperature = table.Column<double>(type: "float", nullable: false),
                    AvgYieldPerHa = table.Column<double>(type: "float", nullable: false),
                    SeedPricePerHectareMdl = table.Column<decimal>(type: "decimal(10,2)", precision: 10, scale: 2, nullable: false),
                    ProductPricePerTonMdl = table.Column<decimal>(type: "decimal(10,2)", precision: 10, scale: 2, nullable: false),
                    LikeabilityModifier = table.Column<double>(type: "float", nullable: false),
                    SuitableSeasonId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Crops", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Crops_Seasons_SuitableSeasonId",
                        column: x => x.SuitableSeasonId,
                        principalTable: "Seasons",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ChatMessages",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Message = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Sender = table.Column<int>(type: "int", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ChatMessages", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ChatMessages_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "EmailNotificationJobs",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    EmailTo = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Subject = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    Body = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: false),
                    ScheduledFor = table.Column<DateTime>(type: "datetime2", nullable: false),
                    IsSent = table.Column<bool>(type: "bit", nullable: false),
                    SentAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EmailNotificationJobs", x => x.Id);
                    table.ForeignKey(
                        name: "FK_EmailNotificationJobs_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "UserHistories",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ActionType = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Title = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    RelatedId = table.Column<int>(type: "int", nullable: true),
                    RelatedType = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    AdditionalData = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserHistories", x => x.Id);
                    table.ForeignKey(
                        name: "FK_UserHistories_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AiRecommendations",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CropId = table.Column<int>(type: "int", nullable: false),
                    LocalityId = table.Column<int>(type: "int", nullable: false),
                    Prompt = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Response = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AiRecommendations", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AiRecommendations_Crops_CropId",
                        column: x => x.CropId,
                        principalTable: "Crops",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_AiRecommendations_Localities_LocalityId",
                        column: x => x.LocalityId,
                        principalTable: "Localities",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_AiRecommendations_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "CropCultures",
                columns: table => new
                {
                    CropsId = table.Column<int>(type: "int", nullable: false),
                    CulturesId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CropCultures", x => new { x.CropsId, x.CulturesId });
                    table.ForeignKey(
                        name: "FK_CropCultures_Crops_CropsId",
                        column: x => x.CropsId,
                        principalTable: "Crops",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_CropCultures_Cultures_CulturesId",
                        column: x => x.CulturesId,
                        principalTable: "Cultures",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "YieldPredictions",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CropId = table.Column<int>(type: "int", nullable: false),
                    LocalityId = table.Column<int>(type: "int", nullable: false),
                    SeasonId = table.Column<int>(type: "int", nullable: false),
                    SoilTypeId = table.Column<int>(type: "int", nullable: false),
                    SeededAreaHectares = table.Column<double>(type: "float", nullable: false),
                    EstimatedYield = table.Column<double>(type: "float", nullable: false),
                    ConfidencePercent = table.Column<int>(type: "int", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_YieldPredictions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_YieldPredictions_Crops_CropId",
                        column: x => x.CropId,
                        principalTable: "Crops",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_YieldPredictions_Localities_LocalityId",
                        column: x => x.LocalityId,
                        principalTable: "Localities",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_YieldPredictions_Seasons_SeasonId",
                        column: x => x.SeasonId,
                        principalTable: "Seasons",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_YieldPredictions_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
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

            migrationBuilder.InsertData(
                table: "Seasons",
                columns: new[] { "Id", "AverageTemperature", "Name" },
                values: new object[,]
                {
                    { 0, -5.0, "Winter" },
                    { 1, 10.0, "Spring" },
                    { 2, 22.0, "Summer" },
                    { 3, 8.0, "Autumn" }
                });

            migrationBuilder.InsertData(
                table: "Users",
                columns: new[] { "Id", "CreatedAt", "Email", "IsSubscribedToNotifications", "PasswordHash", "Role" },
                values: new object[] { new Guid("00000000-0000-0000-0000-000000000001"), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "admin@agrisense.com", false, "$2a$12$L1ujbIuJjalqYmblVlgireCpQt1EG.4DzITMsvZ.pHkc0VVTD86fq", 1 });

            migrationBuilder.InsertData(
                table: "Crops",
                columns: new[] { "Id", "AvgYieldPerHa", "LikeabilityModifier", "MaxTemperature", "MinTemperature", "Name", "OptimalSoilType", "ProductPricePerTonMdl", "SeedPricePerHectareMdl", "SuitableSeasonId" },
                values: new object[,]
                {
                    { 1, 4.5, 0.0, 25.0, 5.0, "Wheat", 1, 0m, 0m, 1 },
                    { 2, 4.0, 0.0, 24.0, 6.0, "Barley", 1, 0m, 0m, 1 },
                    { 3, 6.5, 0.0, 30.0, 10.0, "Corn", 1, 0m, 0m, 1 },
                    { 4, 3.0, 0.0, 30.0, 8.0, "Sunflower", 4, 0m, 0m, 1 },
                    { 5, 3.2000000000000002, 0.0, 25.0, 5.0, "Rapeseed", 4, 0m, 0m, 1 },
                    { 6, 2.7999999999999998, 0.0, 28.0, 10.0, "Soybean", 4, 0m, 0m, 1 },
                    { 7, 2.5, 0.0, 22.0, 5.0, "Peas", 4, 0m, 0m, 1 },
                    { 8, 40.0, 0.0, 25.0, 6.0, "Sugar Beet", 1, 0m, 0m, 1 },
                    { 9, 25.0, 0.0, 22.0, 7.0, "Potato", 4, 0m, 0m, 1 },
                    { 10, 30.0, 0.0, 24.0, 5.0, "Carrot", 4, 0m, 0m, 1 },
                    { 11, 20.0, 0.0, 30.0, -20.0, "Apple", 4, 0m, 0m, 3 },
                    { 12, 15.0, 0.0, 32.0, -18.0, "Plum", 4, 0m, 0m, 3 },
                    { 13, 12.0, 0.0, 30.0, -15.0, "Cherry", 4, 0m, 0m, 3 },
                    { 14, 18.0, 0.0, 28.0, 8.0, "Strawberry", 4, 0m, 0m, 1 },
                    { 15, 10.0, 0.0, 26.0, 5.0, "Raspberry", 4, 0m, 0m, 1 },
                    { 16, 35.0, 0.0, 30.0, 12.0, "Tomato", 4, 0m, 0m, 1 },
                    { 17, 28.0, 0.0, 30.0, 14.0, "Cucumber", 4, 0m, 0m, 1 },
                    { 18, 25.0, 0.0, 32.0, 15.0, "Pepper", 4, 0m, 0m, 1 },
                    { 19, 40.0, 0.0, 22.0, 5.0, "Cabbage", 4, 0m, 0m, 1 },
                    { 20, 30.0, 0.0, 35.0, 18.0, "Watermelon", 4, 0m, 0m, 1 },
                    { 21, 22.0, 0.0, 34.0, 18.0, "Melon", 4, 0m, 0m, 1 },
                    { 22, 25.0, 0.0, 30.0, 15.0, "Pumpkin", 4, 0m, 0m, 1 },
                    { 23, 8.0, 0.0, 28.0, 5.0, "Alfalfa", 1, 0m, 0m, 1 },
                    { 24, 7.0, 0.0, 25.0, 6.0, "Clover", 4, 0m, 0m, 1 },
                    { 25, 2.0, 0.0, 25.0, 8.0, "Flax", 4, 0m, 0m, 1 },
                    { 26, 2.5, 0.0, 30.0, 10.0, "Hemp", 4, 0m, 0m, 1 },
                    { 27, 20.0, 0.0, 25.0, 8.0, "Onion", 4, 0m, 0m, 1 },
                    { 28, 10.0, 0.0, 24.0, 5.0, "Garlic", 4, 0m, 0m, 1 },
                    { 29, 8.0, 0.0, 28.0, -15.0, "Currant", 4, 0m, 0m, 3 },
                    { 30, 7.0, 0.0, 26.0, -20.0, "Blueberry", 4, 0m, 0m, 3 }
                });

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

            migrationBuilder.CreateIndex(
                name: "IX_AiRecommendations_CropId",
                table: "AiRecommendations",
                column: "CropId");

            migrationBuilder.CreateIndex(
                name: "IX_AiRecommendations_LocalityId",
                table: "AiRecommendations",
                column: "LocalityId");

            migrationBuilder.CreateIndex(
                name: "IX_AiRecommendations_UserId",
                table: "AiRecommendations",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_ChatMessages_UserId",
                table: "ChatMessages",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_CropCultures_CulturesId",
                table: "CropCultures",
                column: "CulturesId");

            migrationBuilder.CreateIndex(
                name: "IX_Crops_SuitableSeasonId",
                table: "Crops",
                column: "SuitableSeasonId");

            migrationBuilder.CreateIndex(
                name: "IX_EmailNotificationJobs_IsSent",
                table: "EmailNotificationJobs",
                column: "IsSent");

            migrationBuilder.CreateIndex(
                name: "IX_EmailNotificationJobs_ScheduledFor",
                table: "EmailNotificationJobs",
                column: "ScheduledFor");

            migrationBuilder.CreateIndex(
                name: "IX_EmailNotificationJobs_UserId",
                table: "EmailNotificationJobs",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_UserHistories_CreatedAt",
                table: "UserHistories",
                column: "CreatedAt");

            migrationBuilder.CreateIndex(
                name: "IX_UserHistories_UserId",
                table: "UserHistories",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_Users_Email",
                table: "Users",
                column: "Email",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_YieldPredictions_CropId",
                table: "YieldPredictions",
                column: "CropId");

            migrationBuilder.CreateIndex(
                name: "IX_YieldPredictions_LocalityId",
                table: "YieldPredictions",
                column: "LocalityId");

            migrationBuilder.CreateIndex(
                name: "IX_YieldPredictions_SeasonId",
                table: "YieldPredictions",
                column: "SeasonId");

            migrationBuilder.CreateIndex(
                name: "IX_YieldPredictions_UserId",
                table: "YieldPredictions",
                column: "UserId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AiRecommendations");

            migrationBuilder.DropTable(
                name: "ChatMessages");

            migrationBuilder.DropTable(
                name: "CropCultures");

            migrationBuilder.DropTable(
                name: "EmailNotificationJobs");

            migrationBuilder.DropTable(
                name: "UserHistories");

            migrationBuilder.DropTable(
                name: "YieldPredictions");

            migrationBuilder.DropTable(
                name: "Cultures");

            migrationBuilder.DropTable(
                name: "Crops");

            migrationBuilder.DropTable(
                name: "Localities");

            migrationBuilder.DropTable(
                name: "Users");

            migrationBuilder.DropTable(
                name: "Seasons");
        }
    }
}
