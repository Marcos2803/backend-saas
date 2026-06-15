using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace fourfit.Infra.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddMensalidadeContratoFundacaoSprint2 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "MensalidadeContrato",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ContratoAlunoId = table.Column<long>(type: "bigint", nullable: false),
                    EmpresaId = table.Column<int>(type: "int", nullable: false),
                    EstabelecimentoId = table.Column<int>(type: "int", nullable: false),
                    ClienteAcademiaId = table.Column<long>(type: "bigint", nullable: false),
                    SequenciaCompetencia = table.Column<int>(type: "int", nullable: false),
                    StatusMensalidade = table.Column<int>(type: "int", nullable: false),
                    ValorPlano = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    ValorMatricula = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    ValorBruto = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    ValorDescontoBase = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    ValorDesconto = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    ValorJuros = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    ValorMulta = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    ValorLiquido = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    ValorAberto = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    DataCompetencia = table.Column<DateTime>(type: "datetime2", nullable: false),
                    DataVencimento = table.Column<DateTime>(type: "datetime2", nullable: false),
                    DataEmissao = table.Column<DateTime>(type: "datetime2", nullable: false),
                    DataCancelamento = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ContaReceberId = table.Column<long>(type: "bigint", nullable: true),
                    ReferenciaExterna = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Observacao = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CriadoEm = table.Column<DateTime>(type: "datetime2", nullable: false),
                    AtualizadoEm = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MensalidadeContrato", x => x.Id);
                    table.ForeignKey(
                        name: "FK_MensalidadeContrato_ContratoAluno_ContratoAlunoId",
                        column: x => x.ContratoAlunoId,
                        principalTable: "ContratoAluno",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "PagamentoMensalidade",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MensalidadeContratoId = table.Column<long>(type: "bigint", nullable: false),
                    MetodoPagamento = table.Column<int>(type: "int", nullable: false),
                    StatusPagamento = table.Column<int>(type: "int", nullable: false),
                    ValorRecebido = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    ValorDescontoAplicado = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    ValorJurosAplicado = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    ValorMultaAplicada = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    ValorLiquidoRecebido = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    DataPagamento = table.Column<DateTime>(type: "datetime2", nullable: false),
                    RecebimentoId = table.Column<long>(type: "bigint", nullable: true),
                    ComprovanteReferencia = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Observacao = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CriadoEm = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PagamentoMensalidade", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PagamentoMensalidade_MensalidadeContrato_MensalidadeContratoId",
                        column: x => x.MensalidadeContratoId,
                        principalTable: "MensalidadeContrato",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "UX_MensalidadeContrato_ContaReceberCompat",
                table: "MensalidadeContrato",
                column: "ContaReceberId",
                unique: true,
                filter: "[ContaReceberId] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "UX_MensalidadeContrato_Contrato_Sequencia",
                table: "MensalidadeContrato",
                columns: new[] { "ContratoAlunoId", "SequenciaCompetencia" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_PagamentoMensalidade_MensalidadeContratoId",
                table: "PagamentoMensalidade",
                column: "MensalidadeContratoId");

            migrationBuilder.CreateIndex(
                name: "UX_PagamentoMensalidade_RecebimentoCompat",
                table: "PagamentoMensalidade",
                column: "RecebimentoId",
                unique: true,
                filter: "[RecebimentoId] IS NOT NULL");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "PagamentoMensalidade");

            migrationBuilder.DropTable(
                name: "MensalidadeContrato");
        }
    }
}
