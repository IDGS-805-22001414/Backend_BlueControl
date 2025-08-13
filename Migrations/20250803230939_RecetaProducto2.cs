using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BlueControlWeb.Migrations
{
    /// <inheritdoc />
    public partial class RecetaProducto2 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "UnidadMedida",
                table: "RecetasProductos",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AddColumn<int>(
                name: "MateriaPrimaIdMateriaPrima",
                table: "RecetasProductos",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "ProductoIdProducto",
                table: "RecetasProductos",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AlterColumn<string>(
                name: "UnidadMedida",
                table: "MateriasPrimas",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<decimal>(
                name: "CostoUnitario",
                table: "MateriasPrimas",
                type: "decimal(18,2)",
                nullable: true,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,2)");

            migrationBuilder.CreateIndex(
                name: "IX_RecetasProductos_MateriaPrimaIdMateriaPrima",
                table: "RecetasProductos",
                column: "MateriaPrimaIdMateriaPrima");

            migrationBuilder.CreateIndex(
                name: "IX_RecetasProductos_ProductoIdProducto",
                table: "RecetasProductos",
                column: "ProductoIdProducto");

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

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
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

            migrationBuilder.DropIndex(
                name: "IX_RecetasProductos_ProductoIdProducto",
                table: "RecetasProductos");

            migrationBuilder.DropColumn(
                name: "MateriaPrimaIdMateriaPrima",
                table: "RecetasProductos");

            migrationBuilder.DropColumn(
                name: "ProductoIdProducto",
                table: "RecetasProductos");

            migrationBuilder.AlterColumn<string>(
                name: "UnidadMedida",
                table: "RecetasProductos",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "UnidadMedida",
                table: "MateriasPrimas",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<decimal>(
                name: "CostoUnitario",
                table: "MateriasPrimas",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,2)",
                oldNullable: true);
        }
    }
}
