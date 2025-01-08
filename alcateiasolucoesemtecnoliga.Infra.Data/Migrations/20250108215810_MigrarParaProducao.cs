using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace alcateiasolucoesemtecnoliga.Infra.Data.Migrations
{
    /// <inheritdoc />
    public partial class MigrarParaProducao : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ProfilesResultados_AspNetUsers_UsuariosId",
                table: "ProfilesResultados");

            migrationBuilder.DropIndex(
                name: "IX_ProfilesResultados_UsuariosId",
                table: "ProfilesResultados");

            migrationBuilder.DropColumn(
                name: "UsuariosId",
                table: "ProfilesResultados");

            migrationBuilder.RenameColumn(
                name: "UserId",
                table: "ProfilesResultados",
                newName: "Nome");

            migrationBuilder.AddColumn<string>(
                name: "Email",
                table: "ProfilesResultados",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Email",
                table: "ProfilesResultados");

            migrationBuilder.RenameColumn(
                name: "Nome",
                table: "ProfilesResultados",
                newName: "UserId");

            migrationBuilder.AddColumn<string>(
                name: "UsuariosId",
                table: "ProfilesResultados",
                type: "nvarchar(450)",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_ProfilesResultados_UsuariosId",
                table: "ProfilesResultados",
                column: "UsuariosId");

            migrationBuilder.AddForeignKey(
                name: "FK_ProfilesResultados_AspNetUsers_UsuariosId",
                table: "ProfilesResultados",
                column: "UsuariosId",
                principalTable: "AspNetUsers",
                principalColumn: "Id");
        }
    }
}
