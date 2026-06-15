using fourfit.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace fourfit.Infra.Data.DataConfig
{
    public class ModalidadesConfiguration : IEntityTypeConfiguration<Modalidades>
    {
        public void Configure(EntityTypeBuilder<Modalidades> builder)
        {
            builder.ToTable(nameof(Modalidades));

            builder.HasKey(x => x.Id);

            builder.Property(x => x.Id)
                .ValueGeneratedOnAdd();

            builder.Property(x => x.Descricao)
                .HasColumnType("varchar(120)")
                .IsRequired();

            builder.Property(x => x.PermiteCheckin)
                .HasDefaultValue(false);

            builder.Property(x => x.Status)
                .HasColumnType("varchar(30)")
                .HasDefaultValue("Ativo")
                .IsRequired();
        }
    }
}
