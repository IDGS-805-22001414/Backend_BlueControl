using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BlueControlWeb.Migrations
{
    /// <inheritdoc />
    public partial class ComprasProveedoreees2 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_DetalleCompraProveedor_ComprasProveedores_IdCompraProveedor",
                table: "DetalleCompraProveedor");

            migrationBuilder.DropForeignKey(
                name: "FK_DetalleCompraProveedor_MateriasPrimas_IdMateriaPrima",
                table: "DetalleCompraProveedor");

            migrationBuilder.DropPrimaryKey(
                name: "PK_DetalleCompraProveedor",
                table: "DetalleCompraProveedor");

            migrationBuilder.DropColumn(
                name: "Subtotal",
                table: "DetalleCompraProveedor");

            migrationBuilder.RenameTable(
                name: "DetalleCompraProveedor",
                newName: "DetallesComprasProveedores");

            migrationBuilder.RenameIndex(
                name: "IX_DetalleCompraProveedor_IdMateriaPrima",
                table: "DetallesComprasProveedores",
                newName: "IX_DetallesComprasProveedores_IdMateriaPrima");

            migrationBuilder.RenameIndex(
                name: "IX_DetalleCompraProveedor_IdCompraProveedor",
                table: "DetallesComprasProveedores",
                newName: "IX_DetallesComprasProveedores_IdCompraProveedor");

            migrationBuilder.AddPrimaryKey(
                name: "PK_DetallesComprasProveedores",
                table: "DetallesComprasProveedores",
                column: "IdDetalleCompra");

            migrationBuilder.AddForeignKey(
                name: "FK_DetallesComprasProveedores_ComprasProveedores_IdCompraProveedor",
                table: "DetallesComprasProveedores",
                column: "IdCompraProveedor",
                principalTable: "ComprasProveedores",
                principalColumn: "IdCompraProveedor",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_DetallesComprasProveedores_MateriasPrimas_IdMateriaPrima",
                table: "DetallesComprasProveedores",
                column: "IdMateriaPrima",
                principalTable: "MateriasPrimas",
                principalColumn: "IdMateriaPrima",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_DetallesComprasProveedores_ComprasProveedores_IdCompraProveedor",
                table: "DetallesComprasProveedores");

            migrationBuilder.DropForeignKey(
                name: "FK_DetallesComprasProveedores_MateriasPrimas_IdMateriaPrima",
                table: "DetallesComprasProveedores");

            migrationBuilder.DropPrimaryKey(
                name: "PK_DetallesComprasProveedores",
                table: "DetallesComprasProveedores");

            migrationBuilder.RenameTable(
                name: "DetallesComprasProveedores",
                newName: "DetalleCompraProveedor");

            migrationBuilder.RenameIndex(
                name: "IX_DetallesComprasProveedores_IdMateriaPrima",
                table: "DetalleCompraProveedor",
                newName: "IX_DetalleCompraProveedor_IdMateriaPrima");

            migrationBuilder.RenameIndex(
                name: "IX_DetallesComprasProveedores_IdCompraProveedor",
                table: "DetalleCompraProveedor",
                newName: "IX_DetalleCompraProveedor_IdCompraProveedor");

            migrationBuilder.AddColumn<decimal>(
                name: "Subtotal",
                table: "DetalleCompraProveedor",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddPrimaryKey(
                name: "PK_DetalleCompraProveedor",
                table: "DetalleCompraProveedor",
                column: "IdDetalleCompra");

            migrationBuilder.AddForeignKey(
                name: "FK_DetalleCompraProveedor_ComprasProveedores_IdCompraProveedor",
                table: "DetalleCompraProveedor",
                column: "IdCompraProveedor",
                principalTable: "ComprasProveedores",
                principalColumn: "IdCompraProveedor",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_DetalleCompraProveedor_MateriasPrimas_IdMateriaPrima",
                table: "DetalleCompraProveedor",
                column: "IdMateriaPrima",
                principalTable: "MateriasPrimas",
                principalColumn: "IdMateriaPrima",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
