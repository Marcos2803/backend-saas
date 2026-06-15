using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace fourfit.Infra.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddPartnerOperationLogSprint7 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "PartnerOperationLog",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Provider = table.Column<int>(type: "int", nullable: false),
                    ConfigId = table.Column<long>(type: "bigint", nullable: true),
                    WebhookLogId = table.Column<long>(type: "bigint", nullable: true),
                    EmpresaId = table.Column<int>(type: "int", nullable: true),
                    EstabelecimentoId = table.Column<int>(type: "int", nullable: true),
                    OperationType = table.Column<int>(type: "int", nullable: false),
                    DecisionType = table.Column<int>(type: "int", nullable: false),
                    ClienteAcademiaId = table.Column<long>(type: "bigint", nullable: true),
                    TurmaAulaId = table.Column<long>(type: "bigint", nullable: true),
                    ReservaAulaId = table.Column<long>(type: "bigint", nullable: true),
                    CheckinId = table.Column<long>(type: "bigint", nullable: true),
                    ExternalMemberId = table.Column<string>(type: "varchar(150)", nullable: true),
                    ExternalOccurrenceId = table.Column<string>(type: "varchar(150)", nullable: true),
                    ExternalReservationId = table.Column<string>(type: "varchar(150)", nullable: true),
                    ExternalCheckinId = table.Column<string>(type: "varchar(150)", nullable: true),
                    ExternalStatus = table.Column<string>(type: "varchar(60)", nullable: true),
                    PartnerEligibilityEligible = table.Column<bool>(type: "bit", nullable: true),
                    ResolutionStrategy = table.Column<string>(type: "varchar(80)", nullable: true),
                    Codigo = table.Column<string>(type: "varchar(120)", nullable: true),
                    Mensagem = table.Column<string>(type: "varchar(500)", nullable: true),
                    MotivosSnapshot = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ContratoAlunoId = table.Column<long>(type: "bigint", nullable: true),
                    MensalidadeContratoBloqueanteId = table.Column<long>(type: "bigint", nullable: true),
                    ContratoOperacionalFonte = table.Column<string>(type: "varchar(80)", nullable: true),
                    FinanceiroOperacionalFonte = table.Column<string>(type: "varchar(80)", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PartnerOperationLog", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_PartnerOperationLog_ConfigId_OperationType_CreatedAt",
                table: "PartnerOperationLog",
                columns: new[] { "ConfigId", "OperationType", "CreatedAt" });

            migrationBuilder.CreateIndex(
                name: "IX_PartnerOperationLog_EstabelecimentoId_Provider_CreatedAt",
                table: "PartnerOperationLog",
                columns: new[] { "EstabelecimentoId", "Provider", "CreatedAt" });

            migrationBuilder.CreateIndex(
                name: "IX_PartnerOperationLog_WebhookLogId_CreatedAt",
                table: "PartnerOperationLog",
                columns: new[] { "WebhookLogId", "CreatedAt" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "PartnerOperationLog");
        }
    }
}
