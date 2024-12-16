using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace alcateiasolucoesemtecnoliga.Infra.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddTabelaAgendamentos : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "StatusAgendamento",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    StatusName = table.Column<string>(type: "varchar(50)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_StatusAgendamento", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "TipoServicos",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TipoName = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TipoServicos", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Agendamentos",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ClienteBarbeariaId = table.Column<long>(type: "bigint", nullable: false),
                    ClienteSistemaId = table.Column<long>(type: "bigint", nullable: false),
                    DataAgendamento = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Dia = table.Column<int>(type: "int", nullable: false),
                    Semana = table.Column<string>(type: "varchar(30)", nullable: false),
                    Mes = table.Column<string>(type: "varchar(30)", nullable: false),
                    Ano = table.Column<int>(type: "int", nullable: false),
                    StatusId = table.Column<int>(type: "int", nullable: false),
                    TipoServicoId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Agendamentos", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Agendamentos_ClientesBarbearia_ClienteBarbeariaId",
                        column: x => x.ClienteBarbeariaId,
                        principalTable: "ClientesBarbearia",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Agendamentos_ClientesSistema_ClienteSistemaId",
                        column: x => x.ClienteSistemaId,
                        principalTable: "ClientesSistema",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Agendamentos_StatusAgendamento_StatusId",
                        column: x => x.StatusId,
                        principalTable: "StatusAgendamento",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Agendamentos_TipoServicos_TipoServicoId",
                        column: x => x.TipoServicoId,
                        principalTable: "TipoServicos",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Agendamentos_ClienteBarbeariaId",
                table: "Agendamentos",
                column: "ClienteBarbeariaId");

            migrationBuilder.CreateIndex(
                name: "IX_Agendamentos_ClienteSistemaId",
                table: "Agendamentos",
                column: "ClienteSistemaId");

            migrationBuilder.CreateIndex(
                name: "IX_Agendamentos_StatusId",
                table: "Agendamentos",
                column: "StatusId");

            migrationBuilder.CreateIndex(
                name: "IX_Agendamentos_TipoServicoId",
                table: "Agendamentos",
                column: "TipoServicoId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Agendamentos");

            migrationBuilder.DropTable(
                name: "StatusAgendamento");

            migrationBuilder.DropTable(
                name: "TipoServicos");
        }
    }
}
