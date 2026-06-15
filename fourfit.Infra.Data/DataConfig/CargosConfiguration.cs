using fourfit.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace fourfit.Infra.Data.DataConfig
{
    public class CargosConfiguration : IEntityTypeConfiguration<Cargos>
    {
        public void Configure(EntityTypeBuilder<Cargos> builder)
        {
            builder.ToTable(nameof(Cargos));

            builder.HasKey(x => x.Id);

            builder.Property(x => x.Cargo)
                .HasColumnType("varchar(80)")
                .IsRequired();

            builder.Property(x => x.Descricao)
                .HasColumnType("varchar(200)");
        }
    }
}
