using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace alcateiasolucoesemtecnoliga.Infra.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddProfilesRoles : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ProfilesRoles");

            migrationBuilder.AddColumn<string>(
                name: "AutorizacoesId",
                table: "Profiles",
                type: "nvarchar(450)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "RoleId",
                table: "Profiles",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Profiles_AutorizacoesId",
                table: "Profiles",
                column: "AutorizacoesId");

            migrationBuilder.AddForeignKey(
                name: "FK_Profiles_AspNetRoles_AutorizacoesId",
                table: "Profiles",
                column: "AutorizacoesId",
                principalTable: "AspNetRoles",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Profiles_AspNetRoles_AutorizacoesId",
                table: "Profiles");

            migrationBuilder.DropIndex(
                name: "IX_Profiles_AutorizacoesId",
                table: "Profiles");

            migrationBuilder.DropColumn(
                name: "AutorizacoesId",
                table: "Profiles");

            migrationBuilder.DropColumn(
                name: "RoleId",
                table: "Profiles");

            migrationBuilder.CreateTable(
                name: "ProfilesRoles",
                columns: table => new
                {
                    AutorizacoesId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ProfilesId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ProfilesRoles", x => new { x.AutorizacoesId, x.ProfilesId });
                    table.ForeignKey(
                        name: "FK_ProfilesRoles_AspNetRoles_AutorizacoesId",
                        column: x => x.AutorizacoesId,
                        principalTable: "AspNetRoles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ProfilesRoles_Profiles_ProfilesId",
                        column: x => x.ProfilesId,
                        principalTable: "Profiles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ProfilesRoles_ProfilesId",
                table: "ProfilesRoles",
                column: "ProfilesId");
        }
    }
}
