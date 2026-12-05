using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Edison.Repositorios.MigracionesPagos
{
    /// <inheritdoc />
    public partial class InicialPagos : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterDatabase()
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "Pagos",
                columns: table => new
                {
                    Id = table.Column<string>(type: "varchar(255)", nullable: false),
                    IdReserva = table.Column<string>(type: "varchar(64)", maxLength: 64, nullable: false),
                    Usuario = table.Column<string>(type: "longtext", nullable: false),
                    Importe = table.Column<decimal>(type: "decimal(38,2)", precision: 38, scale: 2, nullable: false),
                    Estado = table.Column<int>(type: "int", nullable: false),
                    FechaCreacion = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                    FechaProcesado = table.Column<DateTime>(type: "datetime(6)", nullable: true),
                    NotificadoAlPrincipal = table.Column<bool>(type: "tinyint(1)", nullable: false),
                    ErrorNotificacion = table.Column<string>(type: "longtext", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Pagos", x => x.Id);
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateIndex(
                name: "IX_Pagos_IdReserva",
                table: "Pagos",
                column: "IdReserva");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Pagos");
        }
    }
}
