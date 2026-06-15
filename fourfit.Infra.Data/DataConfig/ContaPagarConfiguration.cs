using fourfit.Domain.Entities.Financeiro;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace fourfit.Infra.Data.DataConfig
{
    public class ContaPagarConfiguration : IEntityTypeConfiguration<ContaPagar>
    {
        public void Configure(EntityTypeBuilder<ContaPagar> builder)
        {
            builder.ToTable(nameof(ContaPagar));

            builder.HasKey(x => x.Id);

            builder.Property(x => x.Id)
                .ValueGeneratedOnAdd();

            builder.Property(x => x.Descricao)
                .HasColumnType("varchar(300)")
                .IsRequired();

            builder.Property(x => x.CategoriaFinanceira)
                .HasConversion<int>()
                .IsRequired();

            builder.Property(x => x.StatusContaPagar)
                .HasConversion<int>()
                .IsRequired();

            builder.Property(x => x.ValorOriginal).HasColumnType("decimal(18,2)");
            builder.Property(x => x.ValorPago).HasColumnType("decimal(18,2)");

            builder.Property(x => x.DataCompetencia).HasColumnType("datetime2");
            builder.Property(x => x.DataVencimento).HasColumnType("datetime2");
            builder.Property(x => x.DataPagamento).HasColumnType("datetime2").IsRequired(false);
            builder.Property(x => x.CriadoEm).HasColumnType("datetime2");
            builder.Property(x => x.AtualizadoEm).HasColumnType("datetime2").IsRequired(false);

            builder.Property(x => x.FornecedorNome)
                .HasColumnType("varchar(180)")
                .IsRequired();

            builder.Property(x => x.Observacao)
                .HasColumnType("varchar(600)")
                .IsRequired(false);

            builder.HasIndex(x => new { x.EstabelecimentoId, x.StatusContaPagar });
        }
    }
}
