using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Edison.Repositorios.Migrations
{
    /// <inheritdoc />
    public partial class VentasYPrecioDeReserva : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<decimal>(
                name: "PrecioUnitario",
                table: "Reservas",
                type: "decimal(38,2)",
                precision: 38,
                scale: 2,
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.CreateTable(
                name: "Ventas",
                columns: table => new
                {
                    Id = table.Column<string>(type: "varchar(255)", nullable: false),
                    ReservaId = table.Column<string>(type: "varchar(255)", nullable: false),
                    IdPago = table.Column<string>(type: "varchar(64)", maxLength: 64, nullable: false),
                    ModeloNombre = table.Column<string>(type: "varchar(255)", maxLength: 255, nullable: false),
                    Importe = table.Column<decimal>(type: "decimal(38,2)", precision: 38, scale: 2, nullable: false),
                    FechaYHora = table.Column<DateTime>(type: "datetime(6)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Ventas", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Ventas_Reservas_ReservaId",
                        column: x => x.ReservaId,
                        principalTable: "Reservas",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateIndex(
                name: "IX_Ventas_IdPago",
                table: "Ventas",
                column: "IdPago",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Ventas_ReservaId",
                table: "Ventas",
                column: "ReservaId",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Ventas");

            migrationBuilder.DropColumn(
                name: "PrecioUnitario",
                table: "Reservas");
        }
    }
}
