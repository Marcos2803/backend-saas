using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace alcateiasolucoesemtecnoliga.Infra.Data.Migrations
{
    /// <inheritdoc />
    public partial class RemovidoAutorizacoes : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Profiles_AspNetRoles_AutorizacoesId",
                table: "Profiles");

            migrationBuilder.RenameColumn(
                name: "AutorizacoesId",
                table: "Profiles",
                newName: "RolesId");

            migrationBuilder.RenameIndex(
                name: "IX_Profiles_AutorizacoesId",
                table: "Profiles",
                newName: "IX_Profiles_RolesId");

            migrationBuilder.AddForeignKey(
                name: "FK_Profiles_AspNetRoles_RolesId",
                table: "Profiles",
                column: "RolesId",
                principalTable: "AspNetRoles",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Profiles_AspNetRoles_RolesId",
                table: "Profiles");

            migrationBuilder.RenameColumn(
                name: "RolesId",
                table: "Profiles",
                newName: "AutorizacoesId");

            migrationBuilder.RenameIndex(
                name: "IX_Profiles_RolesId",
                table: "Profiles",
                newName: "IX_Profiles_AutorizacoesId");

            migrationBuilder.AddForeignKey(
                name: "FK_Profiles_AspNetRoles_AutorizacoesId",
                table: "Profiles",
                column: "AutorizacoesId",
                principalTable: "AspNetRoles",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
