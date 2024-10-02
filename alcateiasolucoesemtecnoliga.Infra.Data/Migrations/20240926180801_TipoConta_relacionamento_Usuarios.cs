using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace alcateiasolucoesemtecnoliga.Infra.Data.Migrations
{
    /// <inheritdoc />
    public partial class TipoConta_relacionamento_Usuarios : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "TipoConta",
                table: "AspNetUsers",
                newName: "TipoContaId");

            migrationBuilder.CreateTable(
                name: "TipoConta",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Tipo = table.Column<string>(type: "varchar(50)", nullable: false),
                    Descricao = table.Column<string>(type: "varchar(50)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TipoConta", x => x.Id);
                    table.UniqueConstraint("AK_TipoConta_Tipo", x => x.Tipo);
                });

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUsers_TipoContaId",
                table: "AspNetUsers",
                column: "TipoContaId");

            migrationBuilder.AddForeignKey(
                name: "FK_AspNetUsers_TipoConta_TipoContaId",
                table: "AspNetUsers",
                column: "TipoContaId",
                principalTable: "TipoConta",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AspNetUsers_TipoConta_TipoContaId",
                table: "AspNetUsers");

            migrationBuilder.DropTable(
                name: "TipoConta");

            migrationBuilder.DropIndex(
                name: "IX_AspNetUsers_TipoContaId",
                table: "AspNetUsers");

            migrationBuilder.RenameColumn(
                name: "TipoContaId",
                table: "AspNetUsers",
                newName: "TipoConta");
        }
    }
}
