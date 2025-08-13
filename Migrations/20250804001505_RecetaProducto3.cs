using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BlueControlWeb.Migrations
{
    /// <inheritdoc />
    public partial class RecetaProducto3 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_RecetasProductos_MateriasPrimas_MateriaPrimaIdMateriaPrima",
                table: "RecetasProductos");

            migrationBuilder.DropForeignKey(
                name: "FK_RecetasProductos_Productos_ProductoIdProducto",
                table: "RecetasProductos");

            migrationBuilder.DropIndex(
                name: "IX_RecetasProductos_MateriaPrimaIdMateriaPrima",
                table: "RecetasProductos");

            migrationBuilder.DropColumn(
                name: "MateriaPrimaIdMateriaPrima",
                table: "RecetasProductos");

            migrationBuilder.AlterColumn<int>(
                name: "ProductoIdProducto",
                table: "RecetasProductos",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.CreateIndex(
                name: "IX_RecetasProductos_IdMateriaPrima",
                table: "RecetasProductos",
                column: "IdMateriaPrima");

            migrationBuilder.CreateIndex(
                name: "IX_RecetasProductos_IdProducto",
                table: "RecetasProductos",
                column: "IdProducto");

            migrationBuilder.AddForeignKey(
                name: "FK_RecetasProductos_MateriasPrimas_IdMateriaPrima",
                table: "RecetasProductos",
                column: "IdMateriaPrima",
                principalTable: "MateriasPrimas",
                principalColumn: "IdMateriaPrima",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_RecetasProductos_Productos_IdProducto",
                table: "RecetasProductos",
                column: "IdProducto",
                principalTable: "Productos",
                principalColumn: "IdProducto",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_RecetasProductos_Productos_ProductoIdProducto",
                table: "RecetasProductos",
                column: "ProductoIdProducto",
                principalTable: "Productos",
                principalColumn: "IdProducto");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_RecetasProductos_MateriasPrimas_IdMateriaPrima",
                table: "RecetasProductos");

            migrationBuilder.DropForeignKey(
                name: "FK_RecetasProductos_Productos_IdProducto",
                table: "RecetasProductos");

            migrationBuilder.DropForeignKey(
                name: "FK_RecetasProductos_Productos_ProductoIdProducto",
                table: "RecetasProductos");

            migrationBuilder.DropIndex(
                name: "IX_RecetasProductos_IdMateriaPrima",
                table: "RecetasProductos");

            migrationBuilder.DropIndex(
                name: "IX_RecetasProductos_IdProducto",
                table: "RecetasProductos");

            migrationBuilder.AlterColumn<int>(
                name: "ProductoIdProducto",
                table: "RecetasProductos",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AddColumn<int>(
                name: "MateriaPrimaIdMateriaPrima",
                table: "RecetasProductos",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_RecetasProductos_MateriaPrimaIdMateriaPrima",
                table: "RecetasProductos",
                column: "MateriaPrimaIdMateriaPrima");

            migrationBuilder.AddForeignKey(
                name: "FK_RecetasProductos_MateriasPrimas_MateriaPrimaIdMateriaPrima",
                table: "RecetasProductos",
                column: "MateriaPrimaIdMateriaPrima",
                principalTable: "MateriasPrimas",
                principalColumn: "IdMateriaPrima",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_RecetasProductos_Productos_ProductoIdProducto",
                table: "RecetasProductos",
                column: "ProductoIdProducto",
                principalTable: "Productos",
                principalColumn: "IdProducto",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
