using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ChFactory.Requirements.Migrations
{
    /// <inheritdoc />
    public partial class Inicial : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "requisitos_eventos",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "TEXT", nullable: false),
                    Entidade = table.Column<string>(type: "TEXT", nullable: false),
                    EntidadeId = table.Column<Guid>(type: "TEXT", nullable: false),
                    Tipo = table.Column<string>(type: "TEXT", nullable: false),
                    Ator = table.Column<string>(type: "TEXT", nullable: false),
                    Data = table.Column<DateTimeOffset>(type: "TEXT", nullable: false),
                    Detalhes = table.Column<string>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_requisitos_eventos", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "requisitos_requisitos",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "TEXT", nullable: false),
                    ProjetoId = table.Column<Guid>(type: "TEXT", nullable: false),
                    Pergunta = table.Column<string>(type: "TEXT", maxLength: 1000, nullable: false),
                    Resposta = table.Column<string>(type: "TEXT", nullable: true),
                    Origem = table.Column<string>(type: "TEXT", nullable: false),
                    Estado = table.Column<string>(type: "TEXT", nullable: false),
                    CriadoEm = table.Column<DateTimeOffset>(type: "TEXT", nullable: false),
                    RespondidoEm = table.Column<DateTimeOffset>(type: "TEXT", nullable: true),
                    ArquivadoEm = table.Column<DateTimeOffset>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_requisitos_requisitos", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_requisitos_eventos_Entidade_EntidadeId",
                table: "requisitos_eventos",
                columns: new[] { "Entidade", "EntidadeId" });

            migrationBuilder.CreateIndex(
                name: "IX_requisitos_requisitos_ProjetoId_Estado",
                table: "requisitos_requisitos",
                columns: new[] { "ProjetoId", "Estado" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "requisitos_eventos");

            migrationBuilder.DropTable(
                name: "requisitos_requisitos");
        }
    }
}
