using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BlueControlWeb.Migrations
{
    /// <inheritdoc />
    public partial class ComprasProveedornewsModel : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "DetalleCompraProveedor",
                columns: table => new
                {
                    IdDetalle = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    IdCompraProveedor = table.Column<int>(type: "int", nullable: false),
                    IdMateriaPrima = table.Column<int>(type: "int", nullable: false),
                    Cantidad = table.Column<int>(type: "int", nullable: false),
                    PrecioUnitario = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Subtotal = table.Column<decimal>(type: "decimal(18,2)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DetalleCompraProveedor", x => x.IdDetalle);
                    table.ForeignKey(
                        name: "FK_DetalleCompraProveedor_ComprasProveedores_IdCompraProveedor",
                        column: x => x.IdCompraProveedor,
                        principalTable: "ComprasProveedores",
                        principalColumn: "IdCompraProveedor",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_DetalleCompraProveedor_MateriasPrimas_IdMateriaPrima",
                        column: x => x.IdMateriaPrima,
                        principalTable: "MateriasPrimas",
                        principalColumn: "IdMateriaPrima",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_DetalleCompraProveedor_IdCompraProveedor",
                table: "DetalleCompraProveedor",
                column: "IdCompraProveedor");

            migrationBuilder.CreateIndex(
                name: "IX_DetalleCompraProveedor_IdMateriaPrima",
                table: "DetalleCompraProveedor",
                column: "IdMateriaPrima");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "DetalleCompraProveedor");
        }
    }
}
