using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Edison.Repositorios.Migrations
{
    /// <inheritdoc />
    public partial class Initial : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterDatabase()
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "Imagenes",
                columns: table => new
                {
                    Id = table.Column<string>(type: "varchar(255)", nullable: false),
                    Extension = table.Column<string>(type: "longtext", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Imagenes", x => x.Id);
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "Usuarios",
                columns: table => new
                {
                    Nombre = table.Column<string>(type: "varchar(255)", nullable: false),
                    ContraHash = table.Column<string>(type: "varchar(255)", maxLength: 255, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Usuarios", x => x.Nombre);
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "Auditoria",
                columns: table => new
                {
                    FechaYHora = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                    ActorId = table.Column<string>(type: "varchar(255)", nullable: false),
                    Accion = table.Column<int>(type: "int", nullable: false),
                    EntidadAfectada = table.Column<string>(type: "longtext", nullable: false),
                    Concepto = table.Column<string>(type: "longtext", nullable: false),
                    Detalles = table.Column<string>(type: "longtext", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Auditoria", x => new { x.ActorId, x.FechaYHora });
                    table.ForeignKey(
                        name: "FK_Auditoria_Usuarios_ActorId",
                        column: x => x.ActorId,
                        principalTable: "Usuarios",
                        principalColumn: "Nombre",
                        onDelete: ReferentialAction.Restrict);
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "Modelos",
                columns: table => new
                {
                    Nombre = table.Column<string>(type: "varchar(255)", nullable: false),
                    CreadorId = table.Column<string>(type: "varchar(255)", nullable: false),
                    Descripcion = table.Column<string>(type: "longtext", nullable: false),
                    FechaEntrega = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                    Stock = table.Column<uint>(type: "int unsigned", nullable: false),
                    ImagenId = table.Column<string>(type: "varchar(255)", nullable: true),
                    Precio = table.Column<double>(type: "double", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Modelos", x => x.Nombre);
                    table.ForeignKey(
                        name: "FK_Modelos_Imagenes_ImagenId",
                        column: x => x.ImagenId,
                        principalTable: "Imagenes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_Modelos_Usuarios_CreadorId",
                        column: x => x.CreadorId,
                        principalTable: "Usuarios",
                        principalColumn: "Nombre",
                        onDelete: ReferentialAction.Restrict);
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "Reservas",
                columns: table => new
                {
                    Id = table.Column<string>(type: "varchar(255)", nullable: false),
                    ReservanteId = table.Column<string>(type: "varchar(255)", nullable: true),
                    ReservadoId = table.Column<string>(type: "varchar(255)", nullable: true),
                    FechaYHoraCreacion = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                    FechaYHoraUltimaActualizacion = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                    Cantidad = table.Column<uint>(type: "int unsigned", nullable: false),
                    ReservaEstado = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Reservas", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Reservas_Modelos_ReservadoId",
                        column: x => x.ReservadoId,
                        principalTable: "Modelos",
                        principalColumn: "Nombre",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Reservas_Usuarios_ReservanteId",
                        column: x => x.ReservanteId,
                        principalTable: "Usuarios",
                        principalColumn: "Nombre",
                        onDelete: ReferentialAction.Restrict);
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateIndex(
                name: "IX_Modelos_CreadorId",
                table: "Modelos",
                column: "CreadorId");

            migrationBuilder.CreateIndex(
                name: "IX_Modelos_ImagenId",
                table: "Modelos",
                column: "ImagenId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Reservas_ReservadoId",
                table: "Reservas",
                column: "ReservadoId");

            migrationBuilder.CreateIndex(
                name: "IX_Reservas_ReservanteId",
                table: "Reservas",
                column: "ReservanteId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Auditoria");

            migrationBuilder.DropTable(
                name: "Reservas");

            migrationBuilder.DropTable(
                name: "Modelos");

            migrationBuilder.DropTable(
                name: "Imagenes");

            migrationBuilder.DropTable(
                name: "Usuarios");
        }
    }
}
