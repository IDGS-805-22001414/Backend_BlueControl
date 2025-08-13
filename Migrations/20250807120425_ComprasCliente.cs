using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BlueControlWeb.Migrations
{
    /// <inheritdoc />
    public partial class ComprasCliente : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "ComprasClientes",
                columns: table => new
                {
                    IdCompra = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    IdCliente = table.Column<int>(type: "int", nullable: false),
                    IdProducto = table.Column<int>(type: "int", nullable: false),
                    Cantidad = table.Column<int>(type: "int", nullable: false),
                    PrecioPagado = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    DireccionEnvio = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: true),
                    MetodoPago = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    FechaCompra = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Pagado = table.Column<bool>(type: "bit", nullable: false),
                    UrlManualUsuario = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UrlGarantia = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UrlQRApp = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ComprasClientes", x => x.IdCompra);
                    table.ForeignKey(
                        name: "FK_ComprasClientes_Clientes_IdCliente",
                        column: x => x.IdCliente,
                        principalTable: "Clientes",
                        principalColumn: "IdCliente",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ComprasClientes_Productos_IdProducto",
                        column: x => x.IdProducto,
                        principalTable: "Productos",
                        principalColumn: "IdProducto",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ComprasClientes_IdCliente",
                table: "ComprasClientes",
                column: "IdCliente");

            migrationBuilder.CreateIndex(
                name: "IX_ComprasClientes_IdProducto",
                table: "ComprasClientes",
                column: "IdProducto");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ComprasClientes");
        }
    }
}
