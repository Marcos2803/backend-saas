using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace alcateiasolucoesemtecnoliga.Infra.Data.Migrations
{
    /// <inheritdoc />
    public partial class ClienteSistemaUsuario_AjustesRelaciomento : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_ClienteSistemaUsuarios_IdClienteSistema",
                table: "ClienteSistemaUsuarios");

            migrationBuilder.CreateIndex(
                name: "IX_ClienteSistemaUsuarios_IdClienteSistema",
                table: "ClienteSistemaUsuarios",
                column: "IdClienteSistema");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_ClienteSistemaUsuarios_IdClienteSistema",
                table: "ClienteSistemaUsuarios");

            migrationBuilder.CreateIndex(
                name: "IX_ClienteSistemaUsuarios_IdClienteSistema",
                table: "ClienteSistemaUsuarios",
                column: "IdClienteSistema",
                unique: true);
        }
    }
}
