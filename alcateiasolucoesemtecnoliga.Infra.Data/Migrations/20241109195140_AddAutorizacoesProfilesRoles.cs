using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace alcateiasolucoesemtecnoliga.Infra.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddAutorizacoesProfilesRoles : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AspNetRoles_Profiles_ProfilesId",
                table: "AspNetRoles");

            migrationBuilder.DropIndex(
                name: "IX_AspNetRoles_ProfilesId",
                table: "AspNetRoles");

            migrationBuilder.DropColumn(
                name: "ProfilesId",
                table: "AspNetRoles");

            migrationBuilder.AddColumn<string>(
                name: "Nome",
                table: "AspNetRoles",
                type: "nvarchar(max)",
                nullable: true);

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

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ProfilesRoles");

            migrationBuilder.DropColumn(
                name: "Nome",
                table: "AspNetRoles");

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
    }
}
