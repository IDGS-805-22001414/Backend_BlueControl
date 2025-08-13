using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BlueControlWeb.Migrations
{
    /// <inheritdoc />
    public partial class Cotizacion : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "IdCliente",
                table: "Cotizaciones",
                newName: "Cantidad");

            migrationBuilder.RenameColumn(
                name: "Fecha",
                table: "Cotizaciones",
                newName: "FechaCreacion");

            migrationBuilder.RenameColumn(
                name: "Costo",
                table: "Cotizaciones",
                newName: "Total");

            migrationBuilder.AddColumn<decimal>(
                name: "CostoEnvio",
                table: "Cotizaciones",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "CostoInstalacion",
                table: "Cotizaciones",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<string>(
                name: "DireccionEnvio",
                table: "Cotizaciones",
                type: "nvarchar(250)",
                maxLength: 250,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<bool>(
                name: "IncluyeInstalacion",
                table: "Cotizaciones",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "NombreUsuario",
                table: "Cotizaciones",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<decimal>(
                name: "PrecioUnitario",
                table: "Cotizaciones",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CostoEnvio",
                table: "Cotizaciones");

            migrationBuilder.DropColumn(
                name: "CostoInstalacion",
                table: "Cotizaciones");

            migrationBuilder.DropColumn(
                name: "DireccionEnvio",
                table: "Cotizaciones");

            migrationBuilder.DropColumn(
                name: "IncluyeInstalacion",
                table: "Cotizaciones");

            migrationBuilder.DropColumn(
                name: "NombreUsuario",
                table: "Cotizaciones");

            migrationBuilder.DropColumn(
                name: "PrecioUnitario",
                table: "Cotizaciones");

            migrationBuilder.RenameColumn(
                name: "Total",
                table: "Cotizaciones",
                newName: "Costo");

            migrationBuilder.RenameColumn(
                name: "FechaCreacion",
                table: "Cotizaciones",
                newName: "Fecha");

            migrationBuilder.RenameColumn(
                name: "Cantidad",
                table: "Cotizaciones",
                newName: "IdCliente");
        }
    }
}
