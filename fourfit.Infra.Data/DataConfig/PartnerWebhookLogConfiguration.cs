using fourfit.Domain.Entities.Partners;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace fourfit.Infra.Data.DataConfig
{
    public class PartnerWebhookLogConfiguration : IEntityTypeConfiguration<PartnerWebhookLog>
    {
        public void Configure(EntityTypeBuilder<PartnerWebhookLog> builder)
        {
            builder.ToTable(nameof(PartnerWebhookLog));

            builder.HasKey(x => x.Id);

            builder.Property(x => x.Id)
                .ValueGeneratedOnAdd();

            builder.Property(x => x.Provider)
                .HasConversion<int>()
                .IsRequired();

            builder.Property(x => x.ConfigId)
                .IsRequired(false);

            builder.Property(x => x.EstabelecimentoId)
                .IsRequired(false);

            builder.Property(x => x.EventType)
                .HasColumnType("varchar(120)");

            builder.Property(x => x.ExternalEventId)
                .HasColumnType("varchar(150)");

            builder.Property(x => x.IdempotencyKey)
                .HasColumnType("varchar(180)");

            builder.Property(x => x.Payload)
                .HasColumnType("nvarchar(max)");

            builder.Property(x => x.ErrorMessage)
                .HasColumnType("varchar(500)");

            builder.Property(x => x.CreatedAt)
                .HasColumnType("datetime2");

            builder.Property(x => x.ProcessedAt)
                .HasColumnType("datetime2")
                .IsRequired(false);

            builder.HasIndex(x => new { x.IdempotencyKey, x.Provider })
                .IsUnique();

            builder.HasIndex(x => new { x.ConfigId, x.CreatedAt });
            builder.HasIndex(x => new { x.EstabelecimentoId, x.Provider, x.CreatedAt });
        }
    }
}
