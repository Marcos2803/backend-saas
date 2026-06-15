using fourfit.Domain.Entities.Partners;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace fourfit.Infra.Data.DataConfig
{
    public class PartnerMemberMappingConfiguration : IEntityTypeConfiguration<PartnerMemberMapping>
    {
        public void Configure(EntityTypeBuilder<PartnerMemberMapping> builder)
        {
            builder.ToTable(nameof(PartnerMemberMapping));

            builder.HasKey(x => x.Id);

            builder.Property(x => x.Id)
                .ValueGeneratedOnAdd();

            builder.Property(x => x.Provider)
                .HasConversion<int>()
                .IsRequired();

            builder.Property(x => x.ExternalMemberId)
                .HasColumnType("varchar(150)");

            builder.Property(x => x.Email)
                .HasColumnType("varchar(180)");

            builder.Property(x => x.Document)
                .HasColumnType("varchar(40)");

            builder.Property(x => x.Status)
                .HasColumnType("varchar(60)");

            builder.Property(x => x.LastSeenAt)
                .HasColumnType("datetime2")
                .IsRequired(false);

            builder.HasIndex(x => new { x.ExternalMemberId, x.Provider })
                .IsUnique();

            builder.HasIndex(x => new { x.ClienteAcademiaId, x.Provider })
                .IsUnique();
        }
    }
}
