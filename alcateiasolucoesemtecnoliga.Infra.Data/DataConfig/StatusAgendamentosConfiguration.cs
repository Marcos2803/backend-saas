using alcateiasolucoesemtecnologia.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace alcateiasolucoesemtecnoliga.Infra.Data.DataConfig
{
    public class StatusAgendamentosConfiguration : IEntityTypeConfiguration<StatusAgendamento>
    {
        public void Configure(EntityTypeBuilder<StatusAgendamento> builder)
        {
            builder.ToTable(nameof(StatusAgendamento)); 
            builder.HasKey(k => k.Id);

            builder.Property(p => p.StatusName)
                .HasColumnType("varchar(50)")
                .IsRequired();
        }
    }
}
