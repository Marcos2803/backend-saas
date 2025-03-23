using alcateiasolucoesemtecnologia.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace alcateiasolucoesemtecnoliga.Infra.Data.DataConfig
{
    public class GenerosConfiguration : IEntityTypeConfiguration<Generos>
    {
        public void Configure(EntityTypeBuilder<Generos> builder)
        {
            builder.ToTable(nameof(Generos));
            builder.HasKey(x => x.Id);
            builder.Property(x=>x.Name)
                .HasColumnType("varchar(50)")
                .IsRequired() ;
        }
    }
}
