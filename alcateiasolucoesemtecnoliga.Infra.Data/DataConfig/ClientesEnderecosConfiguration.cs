using alcateiasolucoesemtecnologia.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace alcateiasolucoesemtecnoliga.Infra.Data.DataConfig
{
    public class ClientesEnderecosConfiguration : IEntityTypeConfiguration<ClientesEnderecos>
    {
        public void Configure(EntityTypeBuilder<ClientesEnderecos> builder)
        {
            builder.ToTable(nameof(ClientesEnderecos));

            builder.HasKey(k => k.Id);

            builder.Property(p => p.Endereco)
               .HasColumnType("varchar(50)")
               .IsRequired();

            builder.Property(p => p.Numero)
              .IsRequired();

            builder.Property(p => p.Bairro)
                .HasColumnType("varchar(50)")
                .IsRequired();

            builder.Property(p => p.Cidade)
               .HasColumnType("varchar(50)")
               .IsRequired();

            builder.Property(p => p.Estado)
               .HasColumnType("varchar(2)")
               .IsRequired();

            
        }
    }
}
