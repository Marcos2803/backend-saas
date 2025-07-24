using alcateiasolucoesemtecnologia.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace alcateiasolucoesemtecnoliga.Infra.Data.DataConfig
{
    public class LogsErrorConfiguration : IEntityTypeConfiguration<LogsError>
    {
        public void Configure(EntityTypeBuilder<LogsError> builder)
        {
            builder.ToTable(nameof(LogsError));
            builder.HasKey(e => e.Id);
            builder.Property(x => x.Message)
                .HasColumnType("varchar(max)")
                .IsRequired();

        }
    }
}
