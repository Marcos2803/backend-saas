using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace alcateiasolucoesemtecnoliga.Infra.Data.Migrations
{
    /// <inheritdoc />
    public partial class AjustesGeneros : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AspNetUsers_Generos_GenerosId",
                table: "AspNetUsers");

            migrationBuilder.DropColumn(
                name: "GeneroId",
                table: "AspNetUsers");

            migrationBuilder.AddForeignKey(
                name: "FK_AspNetUsers_Generos_GenerosId",
                table: "AspNetUsers",
                column: "GenerosId",
                principalTable: "Generos",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AspNetUsers_Generos_GenerosId",
                table: "AspNetUsers");

            migrationBuilder.AddColumn<int>(
                name: "GeneroId",
                table: "AspNetUsers",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddForeignKey(
                name: "FK_AspNetUsers_Generos_GenerosId",
                table: "AspNetUsers",
                column: "GenerosId",
                principalTable: "Generos",
                principalColumn: "Id");
        }
    }
}
