using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace VideoGameCatalog.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "VideoGames",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Title = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Platform = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Price = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_VideoGames", x => x.Id);
                });

            migrationBuilder.InsertData(
                table: "VideoGames",
                columns: new[] { "Id", "Platform", "Price", "Status", "Title" },
                values: new object[,]
                {
                    { 1, "PC", 1.99m, 2, "Half-Life" },
                    { 2, "Nintendo Switch 2", 79.99m, 0, "Mario Kart World" },
                    { 3, "iOS", 0.00m, 1, "Pokemon GO" },
                    { 4, "Xbox One", 2.99m, 2, "Call of Duty: Advanced Warfare" },
                    { 5, "PC", 29.99m, 1, "Minecraft" },
                    { 6, "Nintendo Switch", 59.99m, 2, "The Legend of Zelda: Breath of the Wild" },
                    { 7, "PC", 49.99m, 1, "Elden Ring" },
                    { 8, "PlayStation 5", 69.99m, 0, "God of War Ragnarök" },
                    { 9, "PC", 14.99m, 2, "Stardew Valley" },
                    { 10, "Xbox Series X", 59.99m, 0, "Halo Infinite" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "VideoGames");
        }
    }
}
