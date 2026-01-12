using alcateiasolucoesemtecnologia.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace alcateiasolucoesemtecnoliga.Infra.Data.DataConfig
{
    public class ServicosPcConfiguration : IEntityTypeConfiguration<ServicosPc>
    {
        public void Configure(EntityTypeBuilder<ServicosPc> builder)
        {
            builder.ToTable("ServicosPc");

            builder.HasKey(s => s.Id);
            builder.Property(s => s.NomeServico)
                   .IsRequired()
                   .HasMaxLength(100);
            builder.Property(s => s.Descricao)
                     .HasMaxLength(500);
        }
    }
}
