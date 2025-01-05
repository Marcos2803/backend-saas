using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace alcateiasolucoesemtecnoliga.Infra.Data.Migrations
{
    /// <inheritdoc />
    public partial class NovaTabelasClientesBlobTipoBlobs : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "TipoBlobs",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Tipo = table.Column<string>(type: "varchar(50)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TipoBlobs", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ClientesBlobs",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TipoBlobsId = table.Column<int>(type: "int", nullable: true),
                    Blobs = table.Column<byte[]>(type: "varbinary(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ClientesBlobs", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ClientesBlobs_TipoBlobs_TipoBlobsId",
                        column: x => x.TipoBlobsId,
                        principalTable: "TipoBlobs",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ClientesBlobs_TipoBlobsId",
                table: "ClientesBlobs",
                column: "TipoBlobsId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ClientesBlobs");

            migrationBuilder.DropTable(
                name: "TipoBlobs");
        }
    }
}
