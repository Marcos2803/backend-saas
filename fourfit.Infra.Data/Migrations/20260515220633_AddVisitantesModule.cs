using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace fourfit.Infra.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddVisitantesModule : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Visitantes",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nome = table.Column<string>(type: "varchar(160)", nullable: false),
                    Telefone = table.Column<string>(type: "varchar(30)", nullable: false),
                    Email = table.Column<string>(type: "varchar(160)", nullable: true),
                    Documento = table.Column<string>(type: "varchar(30)", nullable: true),
                    EmpresaId = table.Column<int>(type: "int", nullable: false),
                    EstabelecimentoId = table.Column<int>(type: "int", nullable: false),
                    Origem = table.Column<string>(type: "varchar(120)", nullable: false),
                    ResponsavelComercialId = table.Column<int>(type: "int", nullable: false),
                    Observacao = table.Column<string>(type: "varchar(1000)", nullable: true),
                    Status = table.Column<int>(type: "int", nullable: false),
                    CanalCaptacao = table.Column<int>(type: "int", nullable: false),
                    TelefoneNormalizado = table.Column<string>(type: "varchar(20)", nullable: false),
                    EmailNormalizado = table.Column<string>(type: "varchar(160)", nullable: true),
                    DocumentoNormalizado = table.Column<string>(type: "varchar(20)", nullable: true),
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    ClienteAcademiaId = table.Column<long>(type: "bigint", nullable: true),
                    PlanoAlunoId = table.Column<long>(type: "bigint", nullable: true),
                    DataCriacao = table.Column<DateTime>(type: "datetime2", nullable: false),
                    DataAtualizacao = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DataConversao = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Visitantes", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Visitantes_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Visitantes_ClientesAcademia_ClienteAcademiaId",
                        column: x => x.ClienteAcademiaId,
                        principalTable: "ClientesAcademia",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Visitantes_Empresas_EmpresaId",
                        column: x => x.EmpresaId,
                        principalTable: "Empresas",
                        principalColumn: "EmpresaId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Visitantes_Estabelecimentos_EstabelecimentoId",
                        column: x => x.EstabelecimentoId,
                        principalTable: "Estabelecimentos",
                        principalColumn: "EstabelecimentoId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Visitantes_Funcionarios_ResponsavelComercialId",
                        column: x => x.ResponsavelComercialId,
                        principalTable: "Funcionarios",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Visitantes_PlanoAluno_PlanoAlunoId",
                        column: x => x.PlanoAlunoId,
                        principalTable: "PlanoAluno",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Visitantes_ClienteAcademiaId",
                table: "Visitantes",
                column: "ClienteAcademiaId");

            migrationBuilder.CreateIndex(
                name: "IX_Visitantes_EmpresaId_DocumentoNormalizado",
                table: "Visitantes",
                columns: new[] { "EmpresaId", "DocumentoNormalizado" });

            migrationBuilder.CreateIndex(
                name: "IX_Visitantes_EmpresaId_EmailNormalizado",
                table: "Visitantes",
                columns: new[] { "EmpresaId", "EmailNormalizado" });

            migrationBuilder.CreateIndex(
                name: "IX_Visitantes_EmpresaId_EstabelecimentoId_Status",
                table: "Visitantes",
                columns: new[] { "EmpresaId", "EstabelecimentoId", "Status" });

            migrationBuilder.CreateIndex(
                name: "IX_Visitantes_EmpresaId_TelefoneNormalizado",
                table: "Visitantes",
                columns: new[] { "EmpresaId", "TelefoneNormalizado" });

            migrationBuilder.CreateIndex(
                name: "IX_Visitantes_EstabelecimentoId",
                table: "Visitantes",
                column: "EstabelecimentoId");

            migrationBuilder.CreateIndex(
                name: "IX_Visitantes_PlanoAlunoId",
                table: "Visitantes",
                column: "PlanoAlunoId");

            migrationBuilder.CreateIndex(
                name: "IX_Visitantes_ResponsavelComercialId",
                table: "Visitantes",
                column: "ResponsavelComercialId");

            migrationBuilder.CreateIndex(
                name: "IX_Visitantes_UserId",
                table: "Visitantes",
                column: "UserId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Visitantes");
        }
    }
}
