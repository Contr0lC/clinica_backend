using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class CLINICA3 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Producto_Tipo_TipoId",
                schema: "PROD",
                table: "Producto");

            migrationBuilder.DropTable(
                name: "Tipo",
                schema: "CAT");

            migrationBuilder.RenameColumn(
                name: "TipoId",
                schema: "PROD",
                table: "Producto",
                newName: "CategoriaId");

            migrationBuilder.RenameIndex(
                name: "IX_Producto_TipoId",
                schema: "PROD",
                table: "Producto",
                newName: "IX_Producto_CategoriaId");

            migrationBuilder.RenameIndex(
                name: "IX_Producto_Nombre_TipoId",
                schema: "PROD",
                table: "Producto",
                newName: "IX_Producto_Nombre_CategoriaId");

            migrationBuilder.CreateTable(
                name: "Categoria",
                schema: "CAT",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nombre = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Descripcion = table.Column<string>(type: "text", nullable: true),
                    Activo = table.Column<bool>(type: "bit", nullable: false),
                    UsuarioCreacion = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    FechaHoraCreacion = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UsuarioActualizacion = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    FechaHoraActualizacion = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UsuarioEliminacion = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    FechaHoraEliminacion = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Categoria", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Categoria_Nombre",
                schema: "CAT",
                table: "Categoria",
                column: "Nombre");

            migrationBuilder.AddForeignKey(
                name: "FK_Producto_Categoria_CategoriaId",
                schema: "PROD",
                table: "Producto",
                column: "CategoriaId",
                principalSchema: "CAT",
                principalTable: "Categoria",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Producto_Categoria_CategoriaId",
                schema: "PROD",
                table: "Producto");

            migrationBuilder.DropTable(
                name: "Categoria",
                schema: "CAT");

            migrationBuilder.RenameColumn(
                name: "CategoriaId",
                schema: "PROD",
                table: "Producto",
                newName: "TipoId");

            migrationBuilder.RenameIndex(
                name: "IX_Producto_Nombre_CategoriaId",
                schema: "PROD",
                table: "Producto",
                newName: "IX_Producto_Nombre_TipoId");

            migrationBuilder.RenameIndex(
                name: "IX_Producto_CategoriaId",
                schema: "PROD",
                table: "Producto",
                newName: "IX_Producto_TipoId");

            migrationBuilder.CreateTable(
                name: "Tipo",
                schema: "CAT",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Activo = table.Column<bool>(type: "bit", nullable: false),
                    Descripcion = table.Column<string>(type: "text", nullable: true),
                    FechaHoraActualizacion = table.Column<DateTime>(type: "datetime2", nullable: true),
                    FechaHoraCreacion = table.Column<DateTime>(type: "datetime2", nullable: false),
                    FechaHoraEliminacion = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Nombre = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    UsuarioActualizacion = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UsuarioCreacion = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    UsuarioEliminacion = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Tipo", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Tipo_Nombre",
                schema: "CAT",
                table: "Tipo",
                column: "Nombre");

            migrationBuilder.AddForeignKey(
                name: "FK_Producto_Tipo_TipoId",
                schema: "PROD",
                table: "Producto",
                column: "TipoId",
                principalSchema: "CAT",
                principalTable: "Tipo",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
