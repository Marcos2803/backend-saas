using fourfit.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace fourfit.Infra.Data.DataConfig
{
    public class ReservaAulaConfiguration : IEntityTypeConfiguration<ReservaAula>
    {
        public void Configure(EntityTypeBuilder<ReservaAula> builder)
        {
            builder.ToTable(nameof(ReservaAula));

            builder.HasKey(x => x.Id);

            builder.Property(x => x.Id)
                .ValueGeneratedOnAdd();

            builder.Property(x => x.Status)
                .HasColumnType("varchar(30)")
                .IsRequired();

            builder.Property(x => x.DataReserva)
                .HasColumnType("datetime2")
                .IsRequired();

            builder.Property(x => x.Observacao)
                .HasColumnType("varchar(300)");

            builder.HasOne(x => x.TurmaAula)
                .WithMany(x => x.ReservasAula)
                .HasForeignKey(x => x.TurmaAulaId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(x => x.ClienteAcademia)
                .WithMany(x => x.ReservasAula)
                .HasForeignKey(x => x.ClienteAcademiaId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
