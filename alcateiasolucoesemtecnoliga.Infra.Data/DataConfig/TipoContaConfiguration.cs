using alcateiasolucoesemtecnologia.Domain.Entities.Account;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace alcateiasolucoesemtecnoliga.Infra.Data.DataConfig
{
    internal class TipoContaConfiguration : IEntityTypeConfiguration<TipoConta>
    {
        public void Configure(EntityTypeBuilder<TipoConta> builder)
        {
            builder.ToTable(nameof(TipoConta));

            builder.Property(x => x.Tipo)
                .HasColumnType("varchar(50)")
                .IsRequired();

            builder.Property(x => x.Descricao)
              .HasColumnType("varchar(200)")
              .IsRequired();

            builder.HasMany(x => x.Usuarios)
               .WithOne(x => x.TipoConta)
               .HasForeignKey(x => x.TipoContaId);


        }
    }
}
