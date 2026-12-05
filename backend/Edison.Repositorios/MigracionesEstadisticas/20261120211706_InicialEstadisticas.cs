using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Edison.Repositorios.MigracionesEstadisticas
{
    /// <inheritdoc />
    public partial class InicialEstadisticas : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterDatabase()
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "Modelos",
                columns: table => new
                {
                    Nombre = table.Column<string>(type: "varchar(128)", maxLength: 128, nullable: false),
                    Eliminado = table.Column<bool>(type: "tinyint(1)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Modelos", x => x.Nombre);
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "Reservas",
                columns: table => new
                {
                    IdReserva = table.Column<string>(type: "varchar(64)", maxLength: 64, nullable: false),
                    Modelo = table.Column<string>(type: "varchar(128)", maxLength: 128, nullable: false),
                    Cantidad = table.Column<uint>(type: "int unsigned", nullable: false),
                    Importe = table.Column<decimal>(type: "decimal(38,2)", precision: 38, scale: 2, nullable: false),
                    FechaConfirmacion = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                    Cancelada = table.Column<bool>(type: "tinyint(1)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Reservas", x => x.IdReserva);
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "Ventas",
                columns: table => new
                {
                    IdVenta = table.Column<string>(type: "varchar(64)", maxLength: 64, nullable: false),
                    IdReserva = table.Column<string>(type: "varchar(64)", maxLength: 64, nullable: false),
                    Modelo = table.Column<string>(type: "varchar(128)", maxLength: 128, nullable: false),
                    Cantidad = table.Column<uint>(type: "int unsigned", nullable: false),
                    Importe = table.Column<decimal>(type: "decimal(38,2)", precision: 38, scale: 2, nullable: false),
                    FechaVenta = table.Column<DateTime>(type: "datetime(6)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Ventas", x => x.IdVenta);
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateIndex(
                name: "IX_Reservas_Modelo",
                table: "Reservas",
                column: "Modelo");

            migrationBuilder.CreateIndex(
                name: "IX_Ventas_FechaVenta",
                table: "Ventas",
                column: "FechaVenta");

            migrationBuilder.CreateIndex(
                name: "IX_Ventas_IdReserva",
                table: "Ventas",
                column: "IdReserva",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Ventas_Modelo",
                table: "Ventas",
                column: "Modelo");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Modelos");

            migrationBuilder.DropTable(
                name: "Reservas");

            migrationBuilder.DropTable(
                name: "Ventas");
        }
    }
}
