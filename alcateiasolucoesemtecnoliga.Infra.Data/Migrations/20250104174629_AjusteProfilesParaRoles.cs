using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace alcateiasolucoesemtecnoliga.Infra.Data.Migrations
{
    /// <inheritdoc />
    public partial class AjusteProfilesParaRoles : Migration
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

            migrationBuilder.DropColumn(
                name: "Roles",
                table: "Profiles");

            migrationBuilder.AddColumn<string>(
                name: "RoleId",
                table: "Profiles",
                type: "nvarchar(450)",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "ProfilesResultados",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UsuariosId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    CaminhoAvatar = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Avatar = table.Column<byte[]>(type: "varbinary(max)", nullable: true),
                    Roles = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Endereco = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Numero = table.Column<int>(type: "int", nullable: false),
                    Bairro = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Cidade = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Estado = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ProfilesResultados", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ProfilesResultados_AspNetUsers_UsuariosId",
                        column: x => x.UsuariosId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateIndex(
                name: "IX_Profiles_RoleId",
                table: "Profiles",
                column: "RoleId");

            migrationBuilder.CreateIndex(
                name: "IX_ProfilesResultados_UsuariosId",
                table: "ProfilesResultados",
                column: "UsuariosId");

            migrationBuilder.AddForeignKey(
                name: "FK_Profiles_AspNetRoles_RoleId",
                table: "Profiles",
                column: "RoleId",
                principalTable: "AspNetRoles",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Profiles_AspNetRoles_RoleId",
                table: "Profiles");

            migrationBuilder.DropTable(
                name: "ProfilesResultados");

            migrationBuilder.DropIndex(
                name: "IX_Profiles_RoleId",
                table: "Profiles");

            migrationBuilder.DropColumn(
                name: "RoleId",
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

            migrationBuilder.AddColumn<string>(
                name: "Roles",
                table: "Profiles",
                type: "nvarchar(max)",
                nullable: true);
        }
    }
}
