using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace fourfit.Infra.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddContratoAlunoFundacaoSprint1 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "ContratoAluno",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ClienteAcademiaId = table.Column<long>(type: "bigint", nullable: false),
                    EmpresaId = table.Column<int>(type: "int", nullable: false),
                    EstabelecimentoId = table.Column<int>(type: "int", nullable: false),
                    PlanoId = table.Column<long>(type: "bigint", nullable: false),
                    PlanoAlunoId = table.Column<long>(type: "bigint", nullable: true),
                    StatusContrato = table.Column<int>(type: "int", nullable: false),
                    TipoCobranca = table.Column<int>(type: "int", nullable: false),
                    ValorPlano = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    ValorMatricula = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    Desconto = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    DataInicio = table.Column<DateTime>(type: "datetime2", nullable: false),
                    DataFimVigencia = table.Column<DateTime>(type: "datetime2", nullable: false),
                    DataCancelamento = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DuracaoMeses = table.Column<int>(type: "int", nullable: false),
                    CriadoEm = table.Column<DateTime>(type: "datetime2", nullable: false),
                    AtualizadoEm = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ContratoAluno", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ContratoAluno_ClientesAcademia_ClienteAcademiaId",
                        column: x => x.ClienteAcademiaId,
                        principalTable: "ClientesAcademia",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_ContratoAluno_PlanoAluno_PlanoAlunoId",
                        column: x => x.PlanoAlunoId,
                        principalTable: "PlanoAluno",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_ContratoAluno_PlanosAcademia_PlanoId",
                        column: x => x.PlanoId,
                        principalTable: "PlanosAcademia",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "CongelamentoContrato",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ContratoAlunoId = table.Column<long>(type: "bigint", nullable: false),
                    DataInicioCongelamento = table.Column<DateTime>(type: "datetime2", nullable: false),
                    DataFimCongelamento = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Motivo = table.Column<string>(type: "varchar(120)", nullable: false),
                    Observacao = table.Column<string>(type: "varchar(250)", nullable: true),
                    CriadoEm = table.Column<DateTime>(type: "datetime2", nullable: false),
                    EncerradoEm = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CongelamentoContrato", x => x.Id);
                    table.ForeignKey(
                        name: "FK_CongelamentoContrato_ContratoAluno_ContratoAlunoId",
                        column: x => x.ContratoAlunoId,
                        principalTable: "ContratoAluno",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "HistoricoContrato",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ContratoAlunoId = table.Column<long>(type: "bigint", nullable: false),
                    TipoEvento = table.Column<int>(type: "int", nullable: false),
                    Descricao = table.Column<string>(type: "varchar(250)", nullable: false),
                    Origem = table.Column<string>(type: "varchar(80)", nullable: false),
                    CriadoEm = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UsuarioResponsavelId = table.Column<string>(type: "varchar(450)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HistoricoContrato", x => x.Id);
                    table.ForeignKey(
                        name: "FK_HistoricoContrato_ContratoAluno_ContratoAlunoId",
                        column: x => x.ContratoAlunoId,
                        principalTable: "ContratoAluno",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_CongelamentoContrato_Contrato_EncerradoEm",
                table: "CongelamentoContrato",
                columns: new[] { "ContratoAlunoId", "EncerradoEm" });

            migrationBuilder.CreateIndex(
                name: "IX_ContratoAluno_PlanoId",
                table: "ContratoAluno",
                column: "PlanoId");

            migrationBuilder.CreateIndex(
                name: "UX_ContratoAluno_AtivoPorContexto",
                table: "ContratoAluno",
                columns: new[] { "ClienteAcademiaId", "EmpresaId", "EstabelecimentoId" },
                unique: true,
                filter: "[StatusContrato] = 2");

            migrationBuilder.CreateIndex(
                name: "UX_ContratoAluno_PlanoAlunoCompat",
                table: "ContratoAluno",
                column: "PlanoAlunoId",
                unique: true,
                filter: "[PlanoAlunoId] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_HistoricoContrato_ContratoAlunoId",
                table: "HistoricoContrato",
                column: "ContratoAlunoId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "CongelamentoContrato");

            migrationBuilder.DropTable(
                name: "HistoricoContrato");

            migrationBuilder.DropTable(
                name: "ContratoAluno");
        }
    }
}
