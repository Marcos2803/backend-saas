using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace alcateiasolucoesemtecnoliga.Infra.Data.Migrations
{
    /// <inheritdoc />
    public partial class AlteradoRelacionamentoTabelaClienteBarbearia : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_ClientesBarbearia_ClientesSistemaId",
                table: "ClientesBarbearia");

            migrationBuilder.CreateIndex(
                name: "IX_ClientesBarbearia_ClientesSistemaId",
                table: "ClientesBarbearia",
                column: "ClientesSistemaId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_ClientesBarbearia_ClientesSistemaId",
                table: "ClientesBarbearia");

            migrationBuilder.CreateIndex(
                name: "IX_ClientesBarbearia_ClientesSistemaId",
                table: "ClientesBarbearia",
                column: "ClientesSistemaId",
                unique: true);
        }
    }
}
