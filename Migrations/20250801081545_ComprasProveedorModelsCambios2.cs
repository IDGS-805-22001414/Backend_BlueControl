using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BlueControlWeb.Migrations
{
    /// <inheritdoc />
    public partial class ComprasProveedorModelsCambios2 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_DetallesComprasProveedores_MateriasPrimas_IdMateriaPrima",
                table: "DetallesComprasProveedores");

            migrationBuilder.AddForeignKey(
                name: "FK_DetallesComprasProveedores_MateriasPrimas_IdMateriaPrima",
                table: "DetallesComprasProveedores",
                column: "IdMateriaPrima",
                principalTable: "MateriasPrimas",
                principalColumn: "IdMateriaPrima",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_DetallesComprasProveedores_MateriasPrimas_IdMateriaPrima",
                table: "DetallesComprasProveedores");

            migrationBuilder.AddForeignKey(
                name: "FK_DetallesComprasProveedores_MateriasPrimas_IdMateriaPrima",
                table: "DetallesComprasProveedores",
                column: "IdMateriaPrima",
                principalTable: "MateriasPrimas",
                principalColumn: "IdMateriaPrima",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
