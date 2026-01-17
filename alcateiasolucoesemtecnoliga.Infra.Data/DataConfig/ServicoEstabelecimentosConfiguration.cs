using alcateiasolucoesemtecnologia.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace alcateiasolucoesemtecnoliga.Infra.Data.DataConfig
{
    public class ServicoEstabelecimentosConfiguration : IEntityTypeConfiguration<ServicosEstalecimentos>
    {
        public void Configure(EntityTypeBuilder<ServicosEstalecimentos> builder)
        {
            builder.ToTable(nameof(ServicosEstalecimentos));

            builder.HasKey(k=>k.Id);

            builder.Property(x => x.Servico)
                .HasColumnType("varchar(50)")
                .IsRequired();

            builder.HasOne(x => x.Estabelecimentos)
                .WithMany(s => s.ServicosEstalecimentos)
                .HasForeignKey(s => s.EstalecimentId);
                


        }
    }
}
