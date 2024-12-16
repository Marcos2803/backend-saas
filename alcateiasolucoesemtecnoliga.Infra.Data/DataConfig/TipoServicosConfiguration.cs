using alcateiasolucoesemtecnologia.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace alcateiasolucoesemtecnoliga.Infra.Data.DataConfig
{
    public class TipoServicosConfiguration : IEntityTypeConfiguration<TipoServicos>
    {
        public void Configure(EntityTypeBuilder<TipoServicos> builder)
        {
            builder.ToTable(nameof(TipoServicos));

            builder.HasKey(k => k.Id);

            builder.Property(p => p.TipoName)
                .HasColumnType("varchar(50)")
                .IsRequired();
        }
    }
}
