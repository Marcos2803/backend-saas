using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace alcateiasolucoesemtecnoliga.Infra.Data.Migrations
{
    /// <inheritdoc />
    public partial class AjusteProfilesParaRelacionamentoBlobs : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Avatar",
                table: "Profiles");

            migrationBuilder.AddColumn<long>(
                name: "BlobId",
                table: "Profiles",
                type: "bigint",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Profiles_BlobId",
                table: "Profiles",
                column: "BlobId");

            migrationBuilder.AddForeignKey(
                name: "FK_Profiles_ClientesBlobs_BlobId",
                table: "Profiles",
                column: "BlobId",
                principalTable: "ClientesBlobs",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Profiles_ClientesBlobs_BlobId",
                table: "Profiles");

            migrationBuilder.DropIndex(
                name: "IX_Profiles_BlobId",
                table: "Profiles");

            migrationBuilder.DropColumn(
                name: "BlobId",
                table: "Profiles");

            migrationBuilder.AddColumn<byte[]>(
                name: "Avatar",
                table: "Profiles",
                type: "varbinary(max)",
                nullable: true);
        }
    }
}
