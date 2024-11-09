using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace alcateiasolucoesemtecnoliga.Infra.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddAutorizacoesProfiles : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Discriminator",
                table: "AspNetRoles",
                type: "nvarchar(13)",
                maxLength: 13,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<int>(
                name: "ProfilesId",
                table: "AspNetRoles",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_AspNetRoles_ProfilesId",
                table: "AspNetRoles",
                column: "ProfilesId");

            migrationBuilder.AddForeignKey(
                name: "FK_AspNetRoles_Profiles_ProfilesId",
                table: "AspNetRoles",
                column: "ProfilesId",
                principalTable: "Profiles",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AspNetRoles_Profiles_ProfilesId",
                table: "AspNetRoles");

            migrationBuilder.DropIndex(
                name: "IX_AspNetRoles_ProfilesId",
                table: "AspNetRoles");

            migrationBuilder.DropColumn(
                name: "Discriminator",
                table: "AspNetRoles");

            migrationBuilder.DropColumn(
                name: "ProfilesId",
                table: "AspNetRoles");
        }
    }
}
