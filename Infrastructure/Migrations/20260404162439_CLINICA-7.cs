using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class CLINICA7 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Categoria_Codigo",
                schema: "CAT",
                table: "Categoria");

            migrationBuilder.RenameTable(
                name: "Producto",
                schema: "PROD",
                newName: "Producto",
                newSchema: "CAT");

            migrationBuilder.CreateIndex(
                name: "IX_Categoria_Codigo",
                schema: "CAT",
                table: "Categoria",
                column: "Codigo");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Categoria_Codigo",
                schema: "CAT",
                table: "Categoria");

            migrationBuilder.RenameTable(
                name: "Producto",
                schema: "CAT",
                newName: "Producto",
                newSchema: "PROD");

            migrationBuilder.CreateIndex(
                name: "IX_Categoria_Codigo",
                schema: "CAT",
                table: "Categoria",
                column: "Codigo",
                unique: true);
        }
    }
}
