using fourfit.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace fourfit.Infra.Data.DataConfig
{
    public class CheckinConfiguration : IEntityTypeConfiguration<Checkin>
    {
        public void Configure(EntityTypeBuilder<Checkin> builder)
        {
            builder.ToTable(nameof(Checkin));

            builder.HasKey(x => x.Id);

            builder.Property(x => x.Id)
                .ValueGeneratedOnAdd();

            builder.Property(x => x.DataHoraCheckin)
                .HasColumnType("datetime2")
                .IsRequired();

            builder.Property(x => x.Status)
                .HasColumnType("varchar(30)")
                .IsRequired();

            builder.Property(x => x.Origem)
                .HasColumnType("varchar(30)")
                .IsRequired();

            builder.Property(x => x.Observacao)
                .HasColumnType("varchar(300)");

            builder.HasOne(x => x.ClienteAcademia)
                .WithMany(x => x.Checkins)
                .HasForeignKey(x => x.ClienteAcademiaId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(x => x.Estabelecimento)
                .WithMany(x => x.Checkins)
                .HasForeignKey(x => x.EstabelecimentoId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(x => x.TurmaAula)
                .WithMany(x => x.Checkins)
                .HasForeignKey(x => x.TurmaAulaId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(x => x.ReservaAula)
                .WithMany(x => x.Checkins)
                .HasForeignKey(x => x.ReservaAulaId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
