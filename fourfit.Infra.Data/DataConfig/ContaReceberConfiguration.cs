using fourfit.Domain.Entities.Financeiro;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace fourfit.Infra.Data.DataConfig
{
    public class ContaReceberConfiguration : IEntityTypeConfiguration<ContaReceber>
    {
        public void Configure(EntityTypeBuilder<ContaReceber> builder)
        {
            builder.ToTable(nameof(ContaReceber));

            builder.HasKey(x => x.Id);

            builder.Property(x => x.Id)
                .ValueGeneratedOnAdd();

            builder.Property(x => x.Descricao)
                .HasColumnType("varchar(300)")
                .IsRequired();

            builder.Property(x => x.OrigemReceita)
                .HasConversion<int>()
                .IsRequired();

            builder.Property(x => x.CategoriaReceita)
                .HasConversion<int>()
                .IsRequired();

            builder.Property(x => x.StatusContaReceber)
                .HasConversion<int>()
                .IsRequired();

            builder.Property(x => x.ValorPlano).HasColumnType("decimal(18,2)");
            builder.Property(x => x.ValorMatricula).HasColumnType("decimal(18,2)");
            builder.Property(x => x.ValorBruto).HasColumnType("decimal(18,2)");
            builder.Property(x => x.ValorDesconto).HasColumnType("decimal(18,2)");
            builder.Property(x => x.ValorJuros).HasColumnType("decimal(18,2)");
            builder.Property(x => x.ValorMulta).HasColumnType("decimal(18,2)");
            builder.Property(x => x.ValorTaxaParceiro).HasColumnType("decimal(18,2)");
            builder.Property(x => x.ValorLiquido).HasColumnType("decimal(18,2)");
            builder.Property(x => x.ValorAberto).HasColumnType("decimal(18,2)");

            builder.Property(x => x.DataCompetencia).HasColumnType("datetime2");
            builder.Property(x => x.DataVencimento).HasColumnType("datetime2");
            builder.Property(x => x.DataEmissao).HasColumnType("datetime2");
            builder.Property(x => x.DataCancelamento).HasColumnType("datetime2").IsRequired(false);
            builder.Property(x => x.DataBaixa).HasColumnType("datetime2").IsRequired(false);
            builder.Property(x => x.CriadoEm).HasColumnType("datetime2");
            builder.Property(x => x.AtualizadoEm).HasColumnType("datetime2").IsRequired(false);

            builder.Property(x => x.ReferenciaExterna)
                .HasColumnType("varchar(150)")
                .IsRequired(false);

            builder.Property(x => x.Observacao)
                .HasColumnType("varchar(600)")
                .IsRequired(false);

            builder.HasIndex(x => new { x.EstabelecimentoId, x.DataCompetencia });
            builder.HasIndex(x => new { x.EstabelecimentoId, x.StatusContaReceber });
            builder.HasIndex(x => new { x.ReferenciaExterna, x.OrigemReceita });
        }
    }
}
