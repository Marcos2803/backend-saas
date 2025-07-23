using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace alcateiasolucoesemtecnoliga.Infra.Data.Migrations
{
    /// <inheritdoc />
    public partial class ClienteSistemaUsuarioId : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_ClienteSistemaUsuarios",
                table: "ClienteSistemaUsuarios");

            migrationBuilder.AddColumn<long>(
                name: "Id",
                table: "ClienteSistemaUsuarios",
                type: "bigint",
                nullable: false,
                defaultValue: 0L)
                .Annotation("SqlServer:Identity", "1, 1");

            migrationBuilder.AddPrimaryKey(
                name: "PK_ClienteSistemaUsuarios",
                table: "ClienteSistemaUsuarios",
                column: "Id");

            migrationBuilder.CreateIndex(
                name: "IX_ClienteSistemaUsuarios_UserId",
                table: "ClienteSistemaUsuarios",
                column: "UserId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_ClienteSistemaUsuarios",
                table: "ClienteSistemaUsuarios");

            migrationBuilder.DropIndex(
                name: "IX_ClienteSistemaUsuarios_UserId",
                table: "ClienteSistemaUsuarios");

            migrationBuilder.DropColumn(
                name: "Id",
                table: "ClienteSistemaUsuarios");

            migrationBuilder.AddPrimaryKey(
                name: "PK_ClienteSistemaUsuarios",
                table: "ClienteSistemaUsuarios",
                column: "UserId");
        }
    }
}
