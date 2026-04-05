using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class CLINICA4 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Observaciones",
                schema: "CAT",
                table: "Proveedor");

            migrationBuilder.DropColumn(
                name: "PersonaResponsable",
                schema: "CAT",
                table: "Proveedor");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Observaciones",
                schema: "CAT",
                table: "Proveedor",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PersonaResponsable",
                schema: "CAT",
                table: "Proveedor",
                type: "nvarchar(300)",
                maxLength: 300,
                nullable: false,
                defaultValue: "");
        }
    }
}
