using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class CLINICA5 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "FechaVencimiento",
                schema: "PROD",
                table: "ProductoFicha");

            migrationBuilder.DropColumn(
                name: "NumeroLote",
                schema: "PROD",
                table: "ProductoFicha");

            migrationBuilder.RenameColumn(
                name: "Cantidad",
                schema: "PROD",
                table: "ProductoFicha",
                newName: "CantidadTotal");

            migrationBuilder.AlterColumn<string>(
                name: "Codigo",
                schema: "PROD",
                table: "ProductoFicha",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(100)",
                oldMaxLength: 100,
                oldNullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Codigo",
                schema: "CAT",
                table: "Categoria",
                type: "nvarchar(10)",
                maxLength: 10,
                nullable: false,
                defaultValue: "");

            migrationBuilder.CreateTable(
                name: "ProductoFichaLote",
                schema: "PROD",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ProductoFichaId = table.Column<long>(type: "bigint", nullable: false),
                    NumeroLote = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    CantidadActual = table.Column<int>(type: "int", nullable: false),
                    CantidadInicial = table.Column<int>(type: "int", nullable: false),
                    FechaVencimiento = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CostoUnitario = table.Column<decimal>(type: "decimal(18,4)", nullable: false),
                    Observaciones = table.Column<string>(type: "text", nullable: true),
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
                    table.PrimaryKey("PK_ProductoFichaLote", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ProductoFichaLote_ProductoFicha_ProductoFichaId",
                        column: x => x.ProductoFichaId,
                        principalSchema: "PROD",
                        principalTable: "ProductoFicha",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ProductoFichaTracking",
                schema: "PROD",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ProductoFichaId = table.Column<long>(type: "bigint", nullable: false),
                    ProductoFichaLoteId = table.Column<long>(type: "bigint", nullable: true),
                    Operacion = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Cantidad = table.Column<int>(type: "int", nullable: false),
                    CantidadAnterior = table.Column<int>(type: "int", nullable: false),
                    CantidadNueva = table.Column<int>(type: "int", nullable: false),
                    FechaOperacion = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UsuarioId = table.Column<long>(type: "bigint", nullable: false),
                    UsuarioNombre = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    Notas = table.Column<string>(type: "text", nullable: true),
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
                    table.PrimaryKey("PK_ProductoFichaTracking", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ProductoFichaTracking_ProductoFichaLote_ProductoFichaLoteId",
                        column: x => x.ProductoFichaLoteId,
                        principalSchema: "PROD",
                        principalTable: "ProductoFichaLote",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_ProductoFichaTracking_ProductoFicha_ProductoFichaId",
                        column: x => x.ProductoFichaId,
                        principalSchema: "PROD",
                        principalTable: "ProductoFicha",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateIndex(
                name: "IX_ProductoFicha_Codigo",
                schema: "PROD",
                table: "ProductoFicha",
                column: "Codigo",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ProductoFichaLote_NumeroLote",
                schema: "PROD",
                table: "ProductoFichaLote",
                column: "NumeroLote");

            migrationBuilder.CreateIndex(
                name: "IX_ProductoFichaLote_ProductoFichaId",
                schema: "PROD",
                table: "ProductoFichaLote",
                column: "ProductoFichaId");

            migrationBuilder.CreateIndex(
                name: "IX_ProductoFichaTracking_FechaOperacion",
                schema: "PROD",
                table: "ProductoFichaTracking",
                column: "FechaOperacion");

            migrationBuilder.CreateIndex(
                name: "IX_ProductoFichaTracking_ProductoFichaId",
                schema: "PROD",
                table: "ProductoFichaTracking",
                column: "ProductoFichaId");

            migrationBuilder.CreateIndex(
                name: "IX_ProductoFichaTracking_ProductoFichaLoteId",
                schema: "PROD",
                table: "ProductoFichaTracking",
                column: "ProductoFichaLoteId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ProductoFichaTracking",
                schema: "PROD");

            migrationBuilder.DropTable(
                name: "ProductoFichaLote",
                schema: "PROD");

            migrationBuilder.DropIndex(
                name: "IX_ProductoFicha_Codigo",
                schema: "PROD",
                table: "ProductoFicha");

            migrationBuilder.DropColumn(
                name: "Codigo",
                schema: "CAT",
                table: "Categoria");

            migrationBuilder.RenameColumn(
                name: "CantidadTotal",
                schema: "PROD",
                table: "ProductoFicha",
                newName: "Cantidad");

            migrationBuilder.AlterColumn<string>(
                name: "Codigo",
                schema: "PROD",
                table: "ProductoFicha",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(20)",
                oldMaxLength: 20);

            migrationBuilder.AddColumn<DateTime>(
                name: "FechaVencimiento",
                schema: "PROD",
                table: "ProductoFicha",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<string>(
                name: "NumeroLote",
                schema: "PROD",
                table: "ProductoFicha",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);
        }
    }
}
