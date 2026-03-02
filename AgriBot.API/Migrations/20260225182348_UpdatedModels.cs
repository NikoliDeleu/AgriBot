using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AgriSense.API.Migrations
{
    /// <inheritdoc />
    public partial class UpdatedModels : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Удаляем FK на Seasons из YieldPredictions
            migrationBuilder.DropForeignKey(
                name: "FK_YieldPredictions_Seasons_SeasonId",
                table: "YieldPredictions");

            // Удаляем таблицу Seasons полностью
            migrationBuilder.DropTable(
                name: "Seasons");

            // Создаём таблицу Seasons заново без IDENTITY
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

            // Восстанавливаем FK для YieldPredictions
            migrationBuilder.AddForeignKey(
                name: "FK_YieldPredictions_Seasons_SeasonId",
                table: "YieldPredictions",
                column: "SeasonId",
                principalTable: "Seasons",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            // Добавляем новое поле в Localities
            migrationBuilder.AddColumn<double>(
                name: "AverageSoilFertility",
                table: "Localities",
                type: "float",
                nullable: false,
                defaultValue: 0.0);

            // Добавляем новое поле и связь в Crops
            migrationBuilder.AddColumn<int>(
                name: "SuitableSeasonId",
                table: "Crops",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_Crops_SuitableSeasonId",
                table: "Crops",
                column: "SuitableSeasonId");

            migrationBuilder.AddForeignKey(
                name: "FK_Crops_Seasons_SuitableSeasonId",
                table: "Crops",
                column: "SuitableSeasonId",
                principalTable: "Seasons",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Crops_Seasons_SuitableSeasonId",
                table: "Crops");

            migrationBuilder.DropForeignKey(
                name: "FK_YieldPredictions_Seasons_SeasonId",
                table: "YieldPredictions");

            migrationBuilder.DropIndex(
                name: "IX_Crops_SuitableSeasonId",
                table: "Crops");

            migrationBuilder.DropColumn(
                name: "AverageSoilFertility",
                table: "Localities");

            migrationBuilder.DropColumn(
                name: "SuitableSeasonId",
                table: "Crops");

            // Удаляем новую таблицу Seasons
            migrationBuilder.DropTable(
                name: "Seasons");

            // Создаём старую таблицу Seasons с IDENTITY
            migrationBuilder.CreateTable(
                name: "Seasons",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    StartMonth = table.Column<int>(type: "int", nullable: false),
                    EndMonth = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Seasons", x => x.Id);
                });

            // Восстанавливаем FK
            migrationBuilder.AddForeignKey(
                name: "FK_YieldPredictions_Seasons_SeasonId",
                table: "YieldPredictions",
                column: "SeasonId",
                principalTable: "Seasons",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
