using alcateiasolucoesemtecnologia.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace alcateiasolucoesemtecnoliga.Infra.Data.DataConfig
{
    public class AgendamentosConfiguration : IEntityTypeConfiguration<Agendamentos>
    {
        public void Configure(EntityTypeBuilder<Agendamentos> builder)
        {
            builder.ToTable(nameof(Agendamentos));
            builder.HasKey(k => k.Id);

            builder.Property(p => p.Semana)
                .HasColumnType("varchar(30)")
                .IsRequired();

            builder.Property(p => p.Mes)
               .HasColumnType("varchar(30)")
               .IsRequired();

            builder.HasOne(cs => cs.ClientesSistema)
                .WithMany(a => a.Agendamentos)
                .HasForeignKey(a => a.ClienteSistemaId)
                .OnDelete(DeleteBehavior.Restrict)
                .IsRequired();

            builder.HasOne(cs => cs.ClientesBarbearia)
               .WithMany(a => a.Agendamentos)
               .HasForeignKey(a => a.ClienteBarbeariaId)
                .OnDelete(DeleteBehavior.Restrict)
               .IsRequired();

            builder.HasOne(cs => cs.StatusAgendamento)
               .WithMany(a => a.Agendamentos)
               .HasForeignKey(a => a.StatusId)
                .OnDelete(DeleteBehavior.Restrict)
               .IsRequired();

            builder.HasOne(cs => cs.TipoServicos)
              .WithMany(a => a.Agendamentos)
              .HasForeignKey(a => a.TipoServicoId)
               .OnDelete(DeleteBehavior.Restrict)
              .IsRequired();
        }
    }
}
