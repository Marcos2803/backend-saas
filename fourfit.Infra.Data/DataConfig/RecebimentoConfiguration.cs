using fourfit.Domain.Entities.Financeiro;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace fourfit.Infra.Data.DataConfig
{
    public class RecebimentoConfiguration : IEntityTypeConfiguration<Recebimento>
    {
        public void Configure(EntityTypeBuilder<Recebimento> builder)
        {
            builder.ToTable(nameof(Recebimento));

            builder.HasKey(x => x.Id);

            builder.Property(x => x.Id)
                .ValueGeneratedOnAdd();

            builder.Property(x => x.MetodoPagamento)
                .HasConversion<int>()
                .IsRequired();

            builder.Property(x => x.ValorRecebido).HasColumnType("decimal(18,2)");
            builder.Property(x => x.ValorDescontoAplicado).HasColumnType("decimal(18,2)");
            builder.Property(x => x.ValorJurosAplicado).HasColumnType("decimal(18,2)");
            builder.Property(x => x.ValorMultaAplicada).HasColumnType("decimal(18,2)");
            builder.Property(x => x.ValorLiquidoRecebido).HasColumnType("decimal(18,2)");

            builder.Property(x => x.DataRecebimento).HasColumnType("datetime2");
            builder.Property(x => x.CriadoEm).HasColumnType("datetime2");

            builder.Property(x => x.ComprovanteReferencia)
                .HasColumnType("varchar(180)")
                .IsRequired(false);

            builder.Property(x => x.Observacao)
                .HasColumnType("varchar(600)")
                .IsRequired(false);

            builder.HasIndex(x => new { x.ContaReceberId, x.DataRecebimento });
        }
    }
}
