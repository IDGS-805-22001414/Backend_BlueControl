using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BlueControlWeb.Migrations
{
    /// <inheritdoc />
    public partial class ComprasProveedoreees : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "PrecioUnitario",
                table: "DetalleCompraProveedor",
                newName: "CostoUnitario");

            migrationBuilder.RenameColumn(
                name: "IdDetalle",
                table: "DetalleCompraProveedor",
                newName: "IdDetalleCompra");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "CostoUnitario",
                table: "DetalleCompraProveedor",
                newName: "PrecioUnitario");

            migrationBuilder.RenameColumn(
                name: "IdDetalleCompra",
                table: "DetalleCompraProveedor",
                newName: "IdDetalle");
        }
    }
}
