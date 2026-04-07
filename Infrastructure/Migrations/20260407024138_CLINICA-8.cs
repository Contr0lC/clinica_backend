using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class CLINICA8 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "ProductoFichaSolicitudAbastecimiento",
                schema: "PROD",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ProductoFichaId = table.Column<long>(type: "bigint", nullable: false),
                    FechaEntregaSolicitada = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CantidadSolicitada = table.Column<int>(type: "int", nullable: false),
                    SolicitanteNombre = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    ProveedorRazonSocial = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: false),
                    ProductoNombre = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    CodigoFicha = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    StockAlMomento = table.Column<int>(type: "int", nullable: false),
                    CorreoEnviado = table.Column<bool>(type: "bit", nullable: false),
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
                    table.PrimaryKey("PK_ProductoFichaSolicitudAbastecimiento", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ProductoFichaSolicitudAbastecimiento_ProductoFicha_ProductoFichaId",
                        column: x => x.ProductoFichaId,
                        principalSchema: "PROD",
                        principalTable: "ProductoFicha",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ProductoFichaSolicitudAbastecimiento_ProductoFichaId",
                schema: "PROD",
                table: "ProductoFichaSolicitudAbastecimiento",
                column: "ProductoFichaId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ProductoFichaSolicitudAbastecimiento",
                schema: "PROD");
        }
    }
}
