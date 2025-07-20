using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace alcateiasolucoesemtecnoliga.Infra.Data.Migrations
{
    /// <inheritdoc />
    public partial class ClienteSistemaNomeProprietario : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<long>(
                name: "EnderecoId",
                table: "ProfilesResultados",
                type: "bigint",
                nullable: false,
                defaultValue: 0L);

            migrationBuilder.AddColumn<string>(
                name: "CEP",
                table: "ClientesSistema",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Email",
                table: "ClientesSistema",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "NomeProprietario",
                table: "ClientesSistema",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Site",
                table: "ClientesSistema",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CEP",
                table: "ClientesBarbearia",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "EnderecoId",
                table: "ProfilesResultados");

            migrationBuilder.DropColumn(
                name: "CEP",
                table: "ClientesSistema");

            migrationBuilder.DropColumn(
                name: "Email",
                table: "ClientesSistema");

            migrationBuilder.DropColumn(
                name: "NomeProprietario",
                table: "ClientesSistema");

            migrationBuilder.DropColumn(
                name: "Site",
                table: "ClientesSistema");

            migrationBuilder.DropColumn(
                name: "CEP",
                table: "ClientesBarbearia");
        }
    }
}
