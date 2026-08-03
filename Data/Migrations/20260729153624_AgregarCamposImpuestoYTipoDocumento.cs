using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace inaApp.Data.Migrations
{
    /// <inheritdoc />
    public partial class AgregarCamposImpuestoYTipoDocumento : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<decimal>(
                name: "DescuentoMaximo",
                table: "Producto",
                type: "decimal(5,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "PorcentajeImpuesto",
                table: "Producto",
                type: "decimal(5,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<int>(
                name: "TipoImpuesto",
                table: "Producto",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "FacturaOrigenId",
                table: "Factura",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "MotivoNotaCredito",
                table: "Factura",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "TipoDocumento",
                table: "Factura",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_Factura_FacturaOrigenId",
                table: "Factura",
                column: "FacturaOrigenId");

            migrationBuilder.AddForeignKey(
                name: "FK_Factura_Factura_FacturaOrigenId",
                table: "Factura",
                column: "FacturaOrigenId",
                principalTable: "Factura",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Factura_Factura_FacturaOrigenId",
                table: "Factura");

            migrationBuilder.DropIndex(
                name: "IX_Factura_FacturaOrigenId",
                table: "Factura");

            migrationBuilder.DropColumn(
                name: "DescuentoMaximo",
                table: "Producto");

            migrationBuilder.DropColumn(
                name: "PorcentajeImpuesto",
                table: "Producto");

            migrationBuilder.DropColumn(
                name: "TipoImpuesto",
                table: "Producto");

            migrationBuilder.DropColumn(
                name: "FacturaOrigenId",
                table: "Factura");

            migrationBuilder.DropColumn(
                name: "MotivoNotaCredito",
                table: "Factura");

            migrationBuilder.DropColumn(
                name: "TipoDocumento",
                table: "Factura");
        }
    }
}
