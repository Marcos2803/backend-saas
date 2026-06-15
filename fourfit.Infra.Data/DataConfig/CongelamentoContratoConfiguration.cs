using fourfit.Domain.Entities.Contratos;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace fourfit.Infra.Data.DataConfig
{
    public class CongelamentoContratoConfiguration : IEntityTypeConfiguration<CongelamentoContrato>
    {
        public void Configure(EntityTypeBuilder<CongelamentoContrato> builder)
        {
            builder.ToTable("CongelamentoContrato");

            builder.HasKey(x => x.Id);

            builder.Property(x => x.Motivo).HasColumnType("varchar(120)").IsRequired();
            builder.Property(x => x.Observacao).HasColumnType("varchar(250)").IsRequired(false);
            builder.Property(x => x.DataInicioCongelamento).IsRequired();
            builder.Property(x => x.CriadoEm).IsRequired();

            builder.HasIndex(x => new { x.ContratoAlunoId, x.EncerradoEm })
                .HasDatabaseName("IX_CongelamentoContrato_Contrato_EncerradoEm");

            builder.HasOne(x => x.ContratoAluno)
                .WithMany(x => x.Congelamentos)
                .HasForeignKey(x => x.ContratoAlunoId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
