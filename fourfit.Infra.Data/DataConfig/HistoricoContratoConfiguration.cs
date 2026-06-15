using fourfit.Domain.Entities.Contratos;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace fourfit.Infra.Data.DataConfig
{
    public class HistoricoContratoConfiguration : IEntityTypeConfiguration<HistoricoContrato>
    {
        public void Configure(EntityTypeBuilder<HistoricoContrato> builder)
        {
            builder.ToTable("HistoricoContrato");

            builder.HasKey(x => x.Id);

            builder.Property(x => x.TipoEvento).HasConversion<int>().IsRequired();
            builder.Property(x => x.Descricao).HasColumnType("varchar(250)").IsRequired();
            builder.Property(x => x.Origem).HasColumnType("varchar(80)").IsRequired();
            builder.Property(x => x.UsuarioResponsavelId).HasColumnType("varchar(450)").IsRequired(false);
            builder.Property(x => x.CriadoEm).IsRequired();

            builder.HasOne(x => x.ContratoAluno)
                .WithMany(x => x.Historicos)
                .HasForeignKey(x => x.ContratoAlunoId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
