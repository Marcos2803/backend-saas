using fourfit.Domain.Entities.Partners;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace fourfit.Infra.Data.DataConfig
{
    public class PartnerReservationMappingConfiguration : IEntityTypeConfiguration<PartnerReservationMapping>
    {
        public void Configure(EntityTypeBuilder<PartnerReservationMapping> builder)
        {
            builder.ToTable(nameof(PartnerReservationMapping));

            builder.HasKey(x => x.Id);

            builder.Property(x => x.Id)
                .ValueGeneratedOnAdd();

            builder.Property(x => x.Provider)
                .HasConversion<int>()
                .IsRequired();

            builder.Property(x => x.ExternalReservationId)
                .HasColumnType("varchar(150)");

            builder.Property(x => x.ExternalMemberId)
                .HasColumnType("varchar(150)");

            builder.Property(x => x.ExternalStatus)
                .HasColumnType("varchar(60)");

            builder.Property(x => x.LastSyncedAt)
                .HasColumnType("datetime2")
                .IsRequired(false);

            builder.HasIndex(x => new { x.ReservaAulaId, x.Provider })
                .IsUnique();

            builder.HasIndex(x => new { x.ExternalReservationId, x.Provider });
        }
    }
}
