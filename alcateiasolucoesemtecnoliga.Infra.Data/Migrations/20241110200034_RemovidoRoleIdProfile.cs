using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace alcateiasolucoesemtecnoliga.Infra.Data.Migrations
{
    /// <inheritdoc />
    public partial class RemovidoRoleIdProfile : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Profiles_AspNetRoles_RolesId",
                table: "Profiles");

            migrationBuilder.DropIndex(
                name: "IX_Profiles_RolesId",
                table: "Profiles");

            migrationBuilder.DropColumn(
                name: "RolesId",
                table: "Profiles");

            migrationBuilder.RenameColumn(
                name: "RoleId",
                table: "Profiles",
                newName: "Roles");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Roles",
                table: "Profiles",
                newName: "RoleId");

            migrationBuilder.AddColumn<string>(
                name: "RolesId",
                table: "Profiles",
                type: "nvarchar(450)",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Profiles_RolesId",
                table: "Profiles",
                column: "RolesId");

            migrationBuilder.AddForeignKey(
                name: "FK_Profiles_AspNetRoles_RolesId",
                table: "Profiles",
                column: "RolesId",
                principalTable: "AspNetRoles",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
