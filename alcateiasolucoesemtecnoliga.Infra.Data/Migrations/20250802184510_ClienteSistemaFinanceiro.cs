using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace alcateiasolucoesemtecnoliga.Infra.Data.Migrations
{
    /// <inheritdoc />
    public partial class ClienteSistemaFinanceiro : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "ClienteSistemaFinanceiro",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Valores = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Status = table.Column<bool>(type: "bit", nullable: false),
                    IdTipoConta = table.Column<int>(type: "int", nullable: false),
                    DiaPagamento = table.Column<long>(type: "bigint", nullable: false),
                    IdClienteSistema = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ClienteSistemaFinanceiro", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ClienteSistemaFinanceiro_ClientesSistema_IdClienteSistema",
                        column: x => x.IdClienteSistema,
                        principalTable: "ClientesSistema",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ClienteSistemaFinanceiro_TipoConta_IdTipoConta",
                        column: x => x.IdTipoConta,
                        principalTable: "TipoConta",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ClienteSistemaFinanceiro_IdClienteSistema",
                table: "ClienteSistemaFinanceiro",
                column: "IdClienteSistema");

            migrationBuilder.CreateIndex(
                name: "IX_ClienteSistemaFinanceiro_IdTipoConta",
                table: "ClienteSistemaFinanceiro",
                column: "IdTipoConta");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ClienteSistemaFinanceiro");
        }
    }
}
