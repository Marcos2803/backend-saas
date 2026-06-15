using System;
using fourfit.Infra.Data.Contexto;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace fourfit.Infra.Data.Migrations
{
    [DbContext(typeof(DataContexto))]
    [Migration("20260516093000_AddVisitanteLinksPublicos")]
    public partial class AddVisitanteLinksPublicos : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "VisitanteLinksPublicos",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Token = table.Column<string>(type: "varchar(80)", nullable: false),
                    EmpresaId = table.Column<int>(type: "int", nullable: false),
                    EstabelecimentoId = table.Column<int>(type: "int", nullable: false),
                    ResponsavelComercialId = table.Column<int>(type: "int", nullable: false),
                    OrigemPadrao = table.Column<string>(type: "varchar(120)", nullable: false),
                    Ativo = table.Column<bool>(type: "bit", nullable: false),
                    DataCriacao = table.Column<DateTime>(type: "datetime2", nullable: false),
                    DataAtualizacao = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_VisitanteLinksPublicos", x => x.Id);
                    table.ForeignKey(
                        name: "FK_VisitanteLinksPublicos_Empresas_EmpresaId",
                        column: x => x.EmpresaId,
                        principalTable: "Empresas",
                        principalColumn: "EmpresaId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_VisitanteLinksPublicos_Estabelecimentos_EstabelecimentoId",
                        column: x => x.EstabelecimentoId,
                        principalTable: "Estabelecimentos",
                        principalColumn: "EstabelecimentoId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_VisitanteLinksPublicos_Funcionarios_ResponsavelComercialId",
                        column: x => x.ResponsavelComercialId,
                        principalTable: "Funcionarios",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_VisitanteLinksPublicos_EmpresaId_EstabelecimentoId_Ativo",
                table: "VisitanteLinksPublicos",
                columns: new[] { "EmpresaId", "EstabelecimentoId", "Ativo" });

            migrationBuilder.CreateIndex(
                name: "IX_VisitanteLinksPublicos_EstabelecimentoId",
                table: "VisitanteLinksPublicos",
                column: "EstabelecimentoId");

            migrationBuilder.CreateIndex(
                name: "IX_VisitanteLinksPublicos_ResponsavelComercialId",
                table: "VisitanteLinksPublicos",
                column: "ResponsavelComercialId");

            migrationBuilder.CreateIndex(
                name: "IX_VisitanteLinksPublicos_Token",
                table: "VisitanteLinksPublicos",
                column: "Token",
                unique: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "VisitanteLinksPublicos");
        }
    }
}
