using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace DosyaPortali.Migrations
{
    /// <inheritdoc />
    public partial class v5 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "CategoryId",
                table: "FileItems",
                type: "int",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "Categories",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Categories", x => x.Id);
                });

            migrationBuilder.InsertData(
                table: "Categories",
                columns: new[] { "Id", "Name" },
                values: new object[,]
                {
                    { 1, "Resmi Evraklar" },
                    { 2, "Kurulumlar ve Araçlar" },
                    { 3, "Medya ve Tasarım Arşivi" },
                    { 4, "Raporlar ve Analizler" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_FileItems_CategoryId",
                table: "FileItems",
                column: "CategoryId");

            migrationBuilder.AddForeignKey(
                name: "FK_FileItems_Categories_CategoryId",
                table: "FileItems",
                column: "CategoryId",
                principalTable: "Categories",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_FileItems_Categories_CategoryId",
                table: "FileItems");

            migrationBuilder.DropTable(
                name: "Categories");

            migrationBuilder.DropIndex(
                name: "IX_FileItems_CategoryId",
                table: "FileItems");

            migrationBuilder.DropColumn(
                name: "CategoryId",
                table: "FileItems");
        }
    }
}
