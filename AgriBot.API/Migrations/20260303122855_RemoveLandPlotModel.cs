using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AgriSense.API.Migrations
{
    /// <inheritdoc />
    public partial class RemoveLandPlotModel : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_YieldPredictions_Crops_CropId",
                table: "YieldPredictions");

            migrationBuilder.DropForeignKey(
                name: "FK_YieldPredictions_LandPlots_LandPlotId",
                table: "YieldPredictions");

            migrationBuilder.DropForeignKey(
                name: "FK_YieldPredictions_Seasons_SeasonId",
                table: "YieldPredictions");

            migrationBuilder.DropTable(
                name: "LandPlots");

            migrationBuilder.DropIndex(
                name: "IX_YieldPredictions_LandPlotId",
                table: "YieldPredictions");

            migrationBuilder.RenameColumn(
                name: "LandPlotId",
                table: "YieldPredictions",
                newName: "SoilTypeId");

            migrationBuilder.AddColumn<int>(
                name: "LocalityId",
                table: "YieldPredictions",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_YieldPredictions_LocalityId",
                table: "YieldPredictions",
                column: "LocalityId");

            migrationBuilder.AddForeignKey(
                name: "FK_YieldPredictions_Crops_CropId",
                table: "YieldPredictions",
                column: "CropId",
                principalTable: "Crops",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_YieldPredictions_Localities_LocalityId",
                table: "YieldPredictions",
                column: "LocalityId",
                principalTable: "Localities",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_YieldPredictions_Seasons_SeasonId",
                table: "YieldPredictions",
                column: "SeasonId",
                principalTable: "Seasons",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_YieldPredictions_Crops_CropId",
                table: "YieldPredictions");

            migrationBuilder.DropForeignKey(
                name: "FK_YieldPredictions_Localities_LocalityId",
                table: "YieldPredictions");

            migrationBuilder.DropForeignKey(
                name: "FK_YieldPredictions_Seasons_SeasonId",
                table: "YieldPredictions");

            migrationBuilder.DropIndex(
                name: "IX_YieldPredictions_LocalityId",
                table: "YieldPredictions");

            migrationBuilder.DropColumn(
                name: "LocalityId",
                table: "YieldPredictions");

            migrationBuilder.RenameColumn(
                name: "SoilTypeId",
                table: "YieldPredictions",
                newName: "LandPlotId");

            migrationBuilder.CreateTable(
                name: "LandPlots",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    LocalityId = table.Column<int>(type: "int", nullable: false),
                    UserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    AreaHectares = table.Column<double>(type: "float", nullable: false),
                    Latitude = table.Column<double>(type: "float", nullable: false),
                    Longitude = table.Column<double>(type: "float", nullable: false),
                    SoilType = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LandPlots", x => x.Id);
                    table.ForeignKey(
                        name: "FK_LandPlots_Localities_LocalityId",
                        column: x => x.LocalityId,
                        principalTable: "Localities",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_LandPlots_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_YieldPredictions_LandPlotId",
                table: "YieldPredictions",
                column: "LandPlotId");

            migrationBuilder.CreateIndex(
                name: "IX_LandPlots_LocalityId",
                table: "LandPlots",
                column: "LocalityId");

            migrationBuilder.CreateIndex(
                name: "IX_LandPlots_UserId",
                table: "LandPlots",
                column: "UserId");

            migrationBuilder.AddForeignKey(
                name: "FK_YieldPredictions_Crops_CropId",
                table: "YieldPredictions",
                column: "CropId",
                principalTable: "Crops",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_YieldPredictions_LandPlots_LandPlotId",
                table: "YieldPredictions",
                column: "LandPlotId",
                principalTable: "LandPlots",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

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
