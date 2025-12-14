using alcateiasolucoesemtecnologia.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace alcateiasolucoesemtecnoliga.Infra.Data.DataConfig
{
    public class TipoUsuarioContratoConfiguration : IEntityTypeConfiguration<TipoUsuarioContrato>
    {
        public void Configure(EntityTypeBuilder<TipoUsuarioContrato> builder)
        {
            builder.ToTable(nameof(TipoUsuarioContrato));

            builder.HasKey(x => x.Id);

            builder.Property(x => x.TipoContrato)
                .HasColumnType("Varchar(50)")
                .IsRequired();

        }
    }
}
