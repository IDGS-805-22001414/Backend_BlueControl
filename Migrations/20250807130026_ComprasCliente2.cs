using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BlueControlWeb.Migrations
{
    /// <inheritdoc />
    public partial class ComprasCliente2 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ComprasClientes_Clientes_IdCliente",
                table: "ComprasClientes");

            migrationBuilder.RenameColumn(
                name: "IdCliente",
                table: "ComprasClientes",
                newName: "IdUsuario");

            migrationBuilder.RenameIndex(
                name: "IX_ComprasClientes_IdCliente",
                table: "ComprasClientes",
                newName: "IX_ComprasClientes_IdUsuario");

            migrationBuilder.AddForeignKey(
                name: "FK_ComprasClientes_Usuarios_IdUsuario",
                table: "ComprasClientes",
                column: "IdUsuario",
                principalTable: "Usuarios",
                principalColumn: "IdUsuario",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ComprasClientes_Usuarios_IdUsuario",
                table: "ComprasClientes");

            migrationBuilder.RenameColumn(
                name: "IdUsuario",
                table: "ComprasClientes",
                newName: "IdCliente");

            migrationBuilder.RenameIndex(
                name: "IX_ComprasClientes_IdUsuario",
                table: "ComprasClientes",
                newName: "IX_ComprasClientes_IdCliente");

            migrationBuilder.AddForeignKey(
                name: "FK_ComprasClientes_Clientes_IdCliente",
                table: "ComprasClientes",
                column: "IdCliente",
                principalTable: "Clientes",
                principalColumn: "IdCliente",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
