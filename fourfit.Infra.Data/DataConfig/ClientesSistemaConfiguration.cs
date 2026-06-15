using fourfit.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace fourfit.Infra.Data.DataConfig
{
    public class ClientesSistemaConfiguration : IEntityTypeConfiguration<ClientesSistema>
    {
        public void Configure(EntityTypeBuilder<ClientesSistema> builder)
        {
            builder.ToTable(nameof(ClientesSistema));
            builder.HasKey(x => x.Id);

            builder.Property(x => x.NomeFantasia)
                .HasColumnType("varchar(50)")
                .IsRequired();

            builder.Property(x => x.Cnpj)
                 .HasColumnType("varchar(14)")
                 .IsRequired();

            builder.Property(x => x.CnpjMask)
                 .HasColumnType("varchar(18)")
                 .IsRequired();
            builder.Property(x => x.Contato)
                 .HasColumnType("varchar(15)")
                 .IsRequired();
        }
    }
}
