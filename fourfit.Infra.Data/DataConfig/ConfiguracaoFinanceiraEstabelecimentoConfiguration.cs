using fourfit.Domain.Entities.Financeiro;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace fourfit.Infra.Data.DataConfig
{
    public class ConfiguracaoFinanceiraEstabelecimentoConfiguration : IEntityTypeConfiguration<ConfiguracaoFinanceiraEstabelecimento>
    {
        public void Configure(EntityTypeBuilder<ConfiguracaoFinanceiraEstabelecimento> builder)
        {
            builder.ToTable(nameof(ConfiguracaoFinanceiraEstabelecimento));

            builder.HasKey(x => x.Id);

            builder.Property(x => x.Id)
                .ValueGeneratedOnAdd();

            builder.Property(x => x.ParceiroReceitaModo)
                .HasConversion<int>()
                .IsRequired();

            builder.Property(x => x.CriadoEm).HasColumnType("datetime2");
            builder.Property(x => x.AtualizadoEm).HasColumnType("datetime2").IsRequired(false);

            builder.HasIndex(x => x.EstabelecimentoId)
                .IsUnique();
        }
    }
}
