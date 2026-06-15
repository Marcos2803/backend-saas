using fourfit.Domain.Entities.Financeiro;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace fourfit.Infra.Data.DataConfig
{
    public class MovimentoCaixaConfiguration : IEntityTypeConfiguration<MovimentoCaixa>
    {
        public void Configure(EntityTypeBuilder<MovimentoCaixa> builder)
        {
            builder.ToTable(nameof(MovimentoCaixa));

            builder.HasKey(x => x.Id);

            builder.Property(x => x.Id)
                .ValueGeneratedOnAdd();

            builder.Property(x => x.TipoMovimento)
                .HasConversion<int>()
                .IsRequired();

            builder.Property(x => x.CategoriaFinanceira)
                .HasConversion<int>()
                .IsRequired();

            builder.Property(x => x.OrigemMovimento)
                .HasConversion<int>()
                .IsRequired();

            builder.Property(x => x.Descricao)
                .HasColumnType("varchar(300)")
                .IsRequired();

            builder.Property(x => x.Valor).HasColumnType("decimal(18,2)");
            builder.Property(x => x.DataMovimento).HasColumnType("datetime2");
            builder.Property(x => x.Competencia).HasColumnType("datetime2");
            builder.Property(x => x.CriadoEm).HasColumnType("datetime2");

            builder.Property(x => x.Observacao)
                .HasColumnType("varchar(600)")
                .IsRequired(false);

            builder.HasIndex(x => new { x.EstabelecimentoId, x.DataMovimento });
        }
    }
}
