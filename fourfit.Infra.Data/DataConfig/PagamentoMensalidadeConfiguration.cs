using fourfit.Domain.Entities.Contratos;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace fourfit.Infra.Data.DataConfig
{
    public class PagamentoMensalidadeConfiguration : IEntityTypeConfiguration<PagamentoMensalidade>
    {
        public void Configure(EntityTypeBuilder<PagamentoMensalidade> builder)
        {
            builder.ToTable("PagamentoMensalidade");

            builder.HasKey(x => x.Id);

            builder.Property(x => x.MetodoPagamento).HasConversion<int>().IsRequired();
            builder.Property(x => x.StatusPagamento).HasConversion<int>().IsRequired();
            builder.Property(x => x.ValorRecebido).HasPrecision(18, 2).IsRequired();
            builder.Property(x => x.ValorDescontoAplicado).HasPrecision(18, 2).IsRequired();
            builder.Property(x => x.ValorJurosAplicado).HasPrecision(18, 2).IsRequired();
            builder.Property(x => x.ValorMultaAplicada).HasPrecision(18, 2).IsRequired();
            builder.Property(x => x.ValorLiquidoRecebido).HasPrecision(18, 2).IsRequired();
            builder.Property(x => x.DataPagamento).IsRequired();
            builder.Property(x => x.CriadoEm).IsRequired();

            builder.HasIndex(x => x.RecebimentoId)
                .IsUnique()
                .HasFilter("[RecebimentoId] IS NOT NULL")
                .HasDatabaseName("UX_PagamentoMensalidade_RecebimentoCompat");

            builder.HasOne(x => x.MensalidadeContrato)
                .WithMany(x => x.Pagamentos)
                .HasForeignKey(x => x.MensalidadeContratoId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
