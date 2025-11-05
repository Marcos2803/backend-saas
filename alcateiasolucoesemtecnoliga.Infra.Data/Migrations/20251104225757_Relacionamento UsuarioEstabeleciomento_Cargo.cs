using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace alcateiasolucoesemtecnoliga.Infra.Data.Migrations
{
    /// <inheritdoc />
    public partial class RelacionamentoUsuarioEstabeleciomento_Cargo : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_UsuarioEstabelecimento_UsuarioEstabelecimentoCargosLst_UsuarioEstabelecimentoCargosCargoId",
                table: "UsuarioEstabelecimento");

            migrationBuilder.DropIndex(
                name: "IX_UsuarioEstabelecimento_UsuarioEstabelecimentoCargosCargoId",
                table: "UsuarioEstabelecimento");

            migrationBuilder.DropColumn(
                name: "UsuarioEstabelecimentoCargosCargoId",
                table: "UsuarioEstabelecimento");

            migrationBuilder.CreateIndex(
                name: "IX_UsuarioEstabelecimento_CargoId",
                table: "UsuarioEstabelecimento",
                column: "CargoId",
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_UsuarioEstabelecimento_UsuarioEstabelecimentoCargosLst_CargoId",
                table: "UsuarioEstabelecimento",
                column: "CargoId",
                principalTable: "UsuarioEstabelecimentoCargosLst",
                principalColumn: "CargoId",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_UsuarioEstabelecimento_UsuarioEstabelecimentoCargosLst_CargoId",
                table: "UsuarioEstabelecimento");

            migrationBuilder.DropIndex(
                name: "IX_UsuarioEstabelecimento_CargoId",
                table: "UsuarioEstabelecimento");

            migrationBuilder.AddColumn<int>(
                name: "UsuarioEstabelecimentoCargosCargoId",
                table: "UsuarioEstabelecimento",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_UsuarioEstabelecimento_UsuarioEstabelecimentoCargosCargoId",
                table: "UsuarioEstabelecimento",
                column: "UsuarioEstabelecimentoCargosCargoId");

            migrationBuilder.AddForeignKey(
                name: "FK_UsuarioEstabelecimento_UsuarioEstabelecimentoCargosLst_UsuarioEstabelecimentoCargosCargoId",
                table: "UsuarioEstabelecimento",
                column: "UsuarioEstabelecimentoCargosCargoId",
                principalTable: "UsuarioEstabelecimentoCargosLst",
                principalColumn: "CargoId");
        }
    }
}
