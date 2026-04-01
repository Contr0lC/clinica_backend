using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class CLINICA2 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.EnsureSchema(
                name: "PROD");

            migrationBuilder.EnsureSchema(
                name: "CAT");

            migrationBuilder.CreateTable(
                name: "Proveedor",
                schema: "CAT",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Ruc = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    RazonSocial = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: false),
                    Direccion = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    CorreoElectronico = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    Telefono = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    PersonaResponsable = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: false),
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
                    table.PrimaryKey("PK_Proveedor", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Tipo",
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
                    table.PrimaryKey("PK_Tipo", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Producto",
                schema: "PROD",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TipoId = table.Column<long>(type: "bigint", nullable: false),
                    Nombre = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: false),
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
                    table.PrimaryKey("PK_Producto", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Producto_Tipo_TipoId",
                        column: x => x.TipoId,
                        principalSchema: "CAT",
                        principalTable: "Tipo",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ProductoFicha",
                schema: "PROD",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Codigo = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    ProductoId = table.Column<long>(type: "bigint", nullable: false),
                    ProveedorId = table.Column<long>(type: "bigint", nullable: false),
                    CostoUnitario = table.Column<decimal>(type: "decimal(18,4)", nullable: false),
                    Cantidad = table.Column<int>(type: "int", nullable: false),
                    NumeroLote = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    FechaVencimiento = table.Column<DateTime>(type: "datetime2", nullable: false),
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
                    table.PrimaryKey("PK_ProductoFicha", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ProductoFicha_Producto_ProductoId",
                        column: x => x.ProductoId,
                        principalSchema: "PROD",
                        principalTable: "Producto",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ProductoFicha_Proveedor_ProveedorId",
                        column: x => x.ProveedorId,
                        principalSchema: "CAT",
                        principalTable: "Proveedor",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Producto_Nombre_TipoId",
                schema: "PROD",
                table: "Producto",
                columns: new[] { "Nombre", "TipoId" });

            migrationBuilder.CreateIndex(
                name: "IX_Producto_TipoId",
                schema: "PROD",
                table: "Producto",
                column: "TipoId");

            migrationBuilder.CreateIndex(
                name: "IX_ProductoFicha_ProductoId",
                schema: "PROD",
                table: "ProductoFicha",
                column: "ProductoId");

            migrationBuilder.CreateIndex(
                name: "IX_ProductoFicha_ProveedorId",
                schema: "PROD",
                table: "ProductoFicha",
                column: "ProveedorId");

            migrationBuilder.CreateIndex(
                name: "IX_Proveedor_RazonSocial",
                schema: "CAT",
                table: "Proveedor",
                column: "RazonSocial");

            migrationBuilder.CreateIndex(
                name: "IX_Proveedor_Ruc",
                schema: "CAT",
                table: "Proveedor",
                column: "Ruc");

            migrationBuilder.CreateIndex(
                name: "IX_Tipo_Nombre",
                schema: "CAT",
                table: "Tipo",
                column: "Nombre");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ProductoFicha",
                schema: "PROD");

            migrationBuilder.DropTable(
                name: "Producto",
                schema: "PROD");

            migrationBuilder.DropTable(
                name: "Proveedor",
                schema: "CAT");

            migrationBuilder.DropTable(
                name: "Tipo",
                schema: "CAT");
        }
    }
}
