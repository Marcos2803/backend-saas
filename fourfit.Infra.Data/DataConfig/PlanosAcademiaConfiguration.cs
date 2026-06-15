using fourfit.Domain.Entities.Generics;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace fourfit.Infra.Data.DataConfig
{
    public class PlanosAcademiaConfiguration : IEntityTypeConfiguration<PlanosAcademia>
    {
        public void Configure(EntityTypeBuilder<PlanosAcademia> builder)
        {
            builder.ToTable("PlanosAcademia");

            builder.HasKey(x => x.Id);

            builder.Property(x => x.Nome)
                .HasColumnType("varchar(100)")
                .IsRequired();

            builder.Property(x => x.Descricao)
                .HasColumnType("varchar(250)")
                .IsRequired();

            builder.Property(x => x.ValorBase)
                .HasPrecision(18, 2)
                .IsRequired();

            builder.Property(x => x.DuracaoMeses).IsRequired();
            builder.Property(x => x.LimiteAulasSemana).IsRequired();
            builder.Property(x => x.AcessoLivre).IsRequired();
            builder.Property(x => x.Ativo).IsRequired();
        }
    }
}
