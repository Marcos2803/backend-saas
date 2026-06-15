using fourfit.Domain.Entities.Partners;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace fourfit.Infra.Data.DataConfig
{
    public class PartnerIntegrationConfigConfiguration : IEntityTypeConfiguration<PartnerIntegrationConfig>
    {
        public void Configure(EntityTypeBuilder<PartnerIntegrationConfig> builder)
        {
            builder.ToTable(nameof(PartnerIntegrationConfig));

            builder.HasKey(x => x.Id);

            builder.Property(x => x.Id)
                .ValueGeneratedOnAdd();

            builder.Property(x => x.Provider)
                .HasConversion<int>()
                .IsRequired();

            builder.Property(x => x.Environment)
                .HasConversion<int>()
                .IsRequired();

            builder.Property(x => x.ExternalPlaceId)
                .HasColumnType("varchar(120)");

            builder.Property(x => x.PartnerApiKey)
                .HasColumnType("varchar(300)");

            builder.Property(x => x.PlaceApiKey)
                .HasColumnType("varchar(300)");

            builder.Property(x => x.ClientId)
                .HasColumnType("varchar(180)");

            builder.Property(x => x.ClientSecret)
                .HasColumnType("varchar(300)");

            builder.Property(x => x.WebhookSecret)
                .HasColumnType("varchar(300)");

            builder.Property(x => x.Timezone)
                .HasColumnType("varchar(80)");

            builder.Property(x => x.CreatedAt)
                .HasColumnType("datetime2");

            builder.Property(x => x.UpdatedAt)
                .HasColumnType("datetime2")
                .IsRequired(false);

            builder.HasIndex(x => new { x.EstabelecimentoId, x.Provider, x.Environment })
                .IsUnique();
        }
    }
}
