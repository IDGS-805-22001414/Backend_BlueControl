using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BlueControlWeb.Migrations
{
    /// <inheritdoc />
    public partial class ComprasProveedorModelsCambios4 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "CantidadRecibida",
                table: "DetallesComprasProveedores",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "ComprobantePago",
                table: "ComprasProveedores",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Estado",
                table: "ComprasProveedores",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "MetodoPago",
                table: "ComprasProveedores",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CantidadRecibida",
                table: "DetallesComprasProveedores");

            migrationBuilder.DropColumn(
                name: "ComprobantePago",
                table: "ComprasProveedores");

            migrationBuilder.DropColumn(
                name: "Estado",
                table: "ComprasProveedores");

            migrationBuilder.DropColumn(
                name: "MetodoPago",
                table: "ComprasProveedores");
        }
    }
}
