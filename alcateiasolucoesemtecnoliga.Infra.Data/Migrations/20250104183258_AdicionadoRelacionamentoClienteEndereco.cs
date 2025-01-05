using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace alcateiasolucoesemtecnoliga.Infra.Data.Migrations
{
    /// <inheritdoc />
    public partial class AdicionadoRelacionamentoClienteEndereco : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Bairro",
                table: "Profiles");

            migrationBuilder.DropColumn(
                name: "Cidade",
                table: "Profiles");

            migrationBuilder.DropColumn(
                name: "Endereco",
                table: "Profiles");

            migrationBuilder.DropColumn(
                name: "Estado",
                table: "Profiles");

            migrationBuilder.DropColumn(
                name: "Numero",
                table: "Profiles");

            migrationBuilder.AddColumn<long>(
                name: "EnderecoId",
                table: "Profiles",
                type: "bigint",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "ClientesEnderecos",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Endereco = table.Column<string>(type: "varchar(50)", nullable: false),
                    Numero = table.Column<int>(type: "int", nullable: false),
                    Bairro = table.Column<string>(type: "varchar(50)", nullable: false),
                    Cidade = table.Column<string>(type: "varchar(50)", nullable: false),
                    Estado = table.Column<string>(type: "varchar(2)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ClientesEnderecos", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Profiles_EnderecoId",
                table: "Profiles",
                column: "EnderecoId");

            migrationBuilder.AddForeignKey(
                name: "FK_Profiles_ClientesEnderecos_EnderecoId",
                table: "Profiles",
                column: "EnderecoId",
                principalTable: "ClientesEnderecos",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Profiles_ClientesEnderecos_EnderecoId",
                table: "Profiles");

            migrationBuilder.DropTable(
                name: "ClientesEnderecos");

            migrationBuilder.DropIndex(
                name: "IX_Profiles_EnderecoId",
                table: "Profiles");

            migrationBuilder.DropColumn(
                name: "EnderecoId",
                table: "Profiles");

            migrationBuilder.AddColumn<string>(
                name: "Bairro",
                table: "Profiles",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Cidade",
                table: "Profiles",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Endereco",
                table: "Profiles",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Estado",
                table: "Profiles",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "Numero",
                table: "Profiles",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }
    }
}
