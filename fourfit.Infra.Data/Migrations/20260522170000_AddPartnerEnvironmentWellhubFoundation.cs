using fourfit.Infra.Data.Contexto;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace fourfit.Infra.Data.Migrations
{
    [DbContext(typeof(DataContexto))]
    [Migration("20260522170000_AddPartnerEnvironmentWellhubFoundation")]
    public partial class AddPartnerEnvironmentWellhubFoundation : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_PartnerIntegrationConfig_EstabelecimentoId_Provider",
                table: "PartnerIntegrationConfig");

            migrationBuilder.AddColumn<int>(
                name: "Environment",
                table: "PartnerIntegrationConfig",
                type: "int",
                nullable: false,
                defaultValue: 2);

            migrationBuilder.CreateIndex(
                name: "IX_PartnerIntegrationConfig_EstabelecimentoId_Provider_Environment",
                table: "PartnerIntegrationConfig",
                columns: new[] { "EstabelecimentoId", "Provider", "Environment" },
                unique: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_PartnerIntegrationConfig_EstabelecimentoId_Provider_Environment",
                table: "PartnerIntegrationConfig");

            migrationBuilder.DropColumn(
                name: "Environment",
                table: "PartnerIntegrationConfig");

            migrationBuilder.CreateIndex(
                name: "IX_PartnerIntegrationConfig_EstabelecimentoId_Provider",
                table: "PartnerIntegrationConfig",
                columns: new[] { "EstabelecimentoId", "Provider" },
                unique: true);
        }
    }
}
