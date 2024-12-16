using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace alcateiasolucoesemtecnoliga.Infra.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddCnpjContatoToTableClientesSistema : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Cnpj",
                table: "ClientesSistema",
                type: "varchar(11)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "CnpjMask",
                table: "ClientesSistema",
                type: "varchar(14)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Contato",
                table: "ClientesSistema",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Cnpj",
                table: "ClientesSistema");

            migrationBuilder.DropColumn(
                name: "CnpjMask",
                table: "ClientesSistema");

            migrationBuilder.DropColumn(
                name: "Contato",
                table: "ClientesSistema");
        }
    }
}
