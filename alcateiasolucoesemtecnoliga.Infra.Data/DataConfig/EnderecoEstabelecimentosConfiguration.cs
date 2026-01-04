using alcateiasolucoesemtecnologia.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace alcateiasolucoesemtecnoliga.Infra.Data.DataConfig
{
    public class EnderecoEstabelecimentosConfiguration : IEntityTypeConfiguration<EnderecoEstabelecimentos>
    {
        public void Configure(EntityTypeBuilder<EnderecoEstabelecimentos> builder)
        {
            builder.ToTable("EnderecoEstabelecimentos");

            builder.HasKey(e => e.Id);

            builder.Property(e => e.Cep)
                .HasColumnType("VARCHAR(20)")
                .IsRequired();

            builder.Property(e => e.Rua)
                .HasColumnType("VARCHAR(50)")
                .IsRequired();

            builder.Property(e => e.Bairro)
                .HasColumnType("VARCHAR(50)")
                .IsRequired();

            builder.Property(e => e.Cidade)
                .HasColumnType("VARCHAR(50)")
                .IsRequired();

            builder.Property(e => e.Estado)
                .HasColumnType("VARCHAR(2)")
                .IsRequired();
        }
    }
}
