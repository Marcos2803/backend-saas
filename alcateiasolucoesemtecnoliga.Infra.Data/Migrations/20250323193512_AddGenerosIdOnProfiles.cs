using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace alcateiasolucoesemtecnoliga.Infra.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddGenerosIdOnProfiles : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Genero",
                table: "ProfilesResultados",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "GenerosId",
                table: "Profiles",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Profiles_GenerosId",
                table: "Profiles",
                column: "GenerosId");

            migrationBuilder.AddForeignKey(
                name: "FK_Profiles_Generos_GenerosId",
                table: "Profiles",
                column: "GenerosId",
                principalTable: "Generos",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Profiles_Generos_GenerosId",
                table: "Profiles");

            migrationBuilder.DropIndex(
                name: "IX_Profiles_GenerosId",
                table: "Profiles");

            migrationBuilder.DropColumn(
                name: "Genero",
                table: "ProfilesResultados");

            migrationBuilder.DropColumn(
                name: "GenerosId",
                table: "Profiles");
        }
    }
}
