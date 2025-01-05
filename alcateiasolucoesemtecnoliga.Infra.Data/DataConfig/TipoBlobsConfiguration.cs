using alcateiasolucoesemtecnologia.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace alcateiasolucoesemtecnoliga.Infra.Data.DataConfig
{
    public class TipoBlobsConfiguration : IEntityTypeConfiguration<TipoBlobs>
    {
        public void Configure(EntityTypeBuilder<TipoBlobs> builder)
        {
            builder.ToTable(nameof(TipoBlobs));
            builder.HasKey(t => t.Id);

            builder.Property(p => p.Tipo)
                .HasColumnType("varchar(50)")
                .IsRequired();

        }
    }
}
