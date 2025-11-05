using alcateiasolucoesemtecnologia.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace alcateiasolucoesemtecnoliga.Infra.Data.DataConfig
{
    public class EstabelecimentosConfiguration : IEntityTypeConfiguration<Estabelecimentos>
    {
        public void Configure(EntityTypeBuilder<Estabelecimentos> builder)
        {
            builder.ToTable(nameof(Estabelecimentos));

            builder.HasKey(k => k.EstabelecimentoId);

            builder.Property(p => p.NomeFantasia)
                .HasColumnType("varchar(50)")
                .IsRequired();

            builder.Property(p => p.RazaoSocial)
               .HasColumnType("varchar(50)")
               .IsRequired();

            builder.Property(p => p.CNPJ)
               .HasColumnType("varchar(18)")
               .IsRequired();

            builder.Property(p => p.Telefone)
               .HasColumnType("varchar(15)")
               .IsRequired();

            builder.Property(p => p.Email)
               .HasColumnType("varchar(50)")
               .IsRequired();

            builder.HasOne(e=>e.EnderecoEstabelecimentos)
                .WithOne(e=>e.Estabelecimentos)
                .HasForeignKey<Estabelecimentos>(e=>e.EnderecoEstabelecimentosId)
                .OnDelete(DeleteBehavior.Cascade);

           
        }
    }
}
