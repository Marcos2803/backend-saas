using fourfit.Domain.Entities.Partners;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace fourfit.Infra.Data.DataConfig
{
    public class PartnerOperationLogConfiguration : IEntityTypeConfiguration<PartnerOperationLog>
    {
        public void Configure(EntityTypeBuilder<PartnerOperationLog> builder)
        {
            builder.ToTable(nameof(PartnerOperationLog));

            builder.HasKey(x => x.Id);

            builder.Property(x => x.Id)
                .ValueGeneratedOnAdd();

            builder.Property(x => x.Provider)
                .HasConversion<int>()
                .IsRequired();

            builder.Property(x => x.OperationType)
                .HasConversion<int>()
                .IsRequired();

            builder.Property(x => x.DecisionType)
                .HasConversion<int>()
                .IsRequired();

            builder.Property(x => x.ExternalMemberId)
                .HasColumnType("varchar(150)");

            builder.Property(x => x.ExternalOccurrenceId)
                .HasColumnType("varchar(150)");

            builder.Property(x => x.ExternalReservationId)
                .HasColumnType("varchar(150)");

            builder.Property(x => x.ExternalCheckinId)
                .HasColumnType("varchar(150)");

            builder.Property(x => x.ExternalStatus)
                .HasColumnType("varchar(60)");

            builder.Property(x => x.ResolutionStrategy)
                .HasColumnType("varchar(80)");

            builder.Property(x => x.Codigo)
                .HasColumnType("varchar(120)");

            builder.Property(x => x.Mensagem)
                .HasColumnType("varchar(500)");

            builder.Property(x => x.MotivosSnapshot)
                .HasColumnType("nvarchar(max)");

            builder.Property(x => x.ContratoOperacionalFonte)
                .HasColumnType("varchar(80)");

            builder.Property(x => x.FinanceiroOperacionalFonte)
                .HasColumnType("varchar(80)");

            builder.Property(x => x.CreatedAt)
                .HasColumnType("datetime2");

            builder.HasIndex(x => new { x.WebhookLogId, x.CreatedAt });
            builder.HasIndex(x => new { x.EstabelecimentoId, x.Provider, x.CreatedAt });
            builder.HasIndex(x => new { x.ConfigId, x.OperationType, x.CreatedAt });
        }
    }
}
