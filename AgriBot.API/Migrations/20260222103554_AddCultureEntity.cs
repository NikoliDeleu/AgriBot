using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AgriSense.API.Migrations
{
    /// <inheritdoc />
    public partial class AddCultureEntity : Migration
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

            migrationBuilder.CreateIndex(
                name: "IX_CropCultures_CulturesId",
                table: "CropCultures",
                column: "CulturesId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "CropCultures");

            migrationBuilder.DropTable(
                name: "Cultures");
        }
    }
}
