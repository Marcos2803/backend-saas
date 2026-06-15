using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace fourfit.Infra.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddAuthMagicLinks : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "AuthMagicLinks",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    VisitanteId = table.Column<long>(type: "bigint", nullable: true),
                    EmailSnapshot = table.Column<string>(type: "varchar(160)", nullable: false),
                    Purpose = table.Column<int>(type: "int", nullable: false),
                    TokenHash = table.Column<string>(type: "varchar(128)", nullable: false),
                    RedirectPath = table.Column<string>(type: "varchar(300)", nullable: false),
                    ExpiresAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ConsumedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    RevokedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedByIp = table.Column<string>(type: "varchar(64)", nullable: true),
                    ConsumedByIp = table.Column<string>(type: "varchar(64)", nullable: true),
                    UserAgent = table.Column<string>(type: "varchar(300)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AuthMagicLinks", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AuthMagicLinks_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_AuthMagicLinks_Visitantes_VisitanteId",
                        column: x => x.VisitanteId,
                        principalTable: "Visitantes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_AuthMagicLinks_TokenHash",
                table: "AuthMagicLinks",
                column: "TokenHash",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_AuthMagicLinks_UserId_Purpose_ConsumedAt",
                table: "AuthMagicLinks",
                columns: new[] { "UserId", "Purpose", "ConsumedAt" });

            migrationBuilder.CreateIndex(
                name: "IX_AuthMagicLinks_VisitanteId",
                table: "AuthMagicLinks",
                column: "VisitanteId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AuthMagicLinks");
        }
    }
}
