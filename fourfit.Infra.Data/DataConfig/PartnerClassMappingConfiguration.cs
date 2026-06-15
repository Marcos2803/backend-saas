using fourfit.Domain.Entities.Partners;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace fourfit.Infra.Data.DataConfig
{
    public class PartnerClassMappingConfiguration : IEntityTypeConfiguration<PartnerClassMapping>
    {
        public void Configure(EntityTypeBuilder<PartnerClassMapping> builder)
        {
            builder.ToTable(nameof(PartnerClassMapping));

            builder.HasKey(x => x.Id);

            builder.Property(x => x.Id)
                .ValueGeneratedOnAdd();

            builder.Property(x => x.Provider)
                .HasConversion<int>()
                .IsRequired();

            builder.Property(x => x.ExternalEventId)
                .HasColumnType("varchar(150)");

            builder.Property(x => x.ExternalOccurrenceId)
                .HasColumnType("varchar(150)");

            builder.Property(x => x.ExternalStatus)
                .HasColumnType("varchar(60)");

            builder.Property(x => x.SyncStatus)
                .HasConversion<int>()
                .IsRequired();

            builder.Property(x => x.LastSyncedAt)
                .HasColumnType("datetime2")
                .IsRequired(false);

            builder.HasIndex(x => new { x.TurmaAulaId, x.Provider })
                .IsUnique();

            builder.HasIndex(x => new { x.ExternalOccurrenceId, x.Provider });
        }
    }
}
