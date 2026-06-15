using fourfit.Domain.Entities.Partners;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace fourfit.Infra.Data.DataConfig
{
    public class PartnerCheckinMappingConfiguration : IEntityTypeConfiguration<PartnerCheckinMapping>
    {
        public void Configure(EntityTypeBuilder<PartnerCheckinMapping> builder)
        {
            builder.ToTable(nameof(PartnerCheckinMapping));

            builder.HasKey(x => x.Id);

            builder.Property(x => x.Id)
                .ValueGeneratedOnAdd();

            builder.Property(x => x.Provider)
                .HasConversion<int>()
                .IsRequired();

            builder.Property(x => x.ExternalCheckinId)
                .HasColumnType("varchar(150)");

            builder.Property(x => x.ValidationToken)
                .HasColumnType("varchar(250)");

            builder.Property(x => x.ExternalStatus)
                .HasColumnType("varchar(60)");

            builder.Property(x => x.LastSyncedAt)
                .HasColumnType("datetime2")
                .IsRequired(false);

            builder.HasIndex(x => new { x.CheckinId, x.Provider })
                .IsUnique();

            builder.HasIndex(x => new { x.ExternalCheckinId, x.Provider });
        }
    }
}
