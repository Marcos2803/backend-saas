using fourfit.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace fourfit.Infra.Data.DataConfig
{
    public class TurmaAulaConfiguration : IEntityTypeConfiguration<TurmaAula>
    {
        public void Configure(EntityTypeBuilder<TurmaAula> builder)
        {
            builder.ToTable(nameof(TurmaAula));

            builder.HasKey(x => x.Id);

            builder.Property(x => x.Id)
                .ValueGeneratedOnAdd();

            builder.Property(x => x.GradeHorarioId)
                .IsRequired(false);

            builder.Property(x => x.Titulo)
                .HasColumnType("varchar(120)")
                .IsRequired();

            builder.Property(x => x.Descricao)
                .HasColumnType("varchar(300)");

            builder.Property(x => x.DataAula)
                .HasColumnType("date");

            builder.Property(x => x.HoraInicio)
                .HasColumnType("time");

            builder.Property(x => x.HoraFim)
                .HasColumnType("time");

            builder.Property(x => x.CapacidadeMaxima)
                .IsRequired();

            builder.Property(x => x.PermiteListaEspera)
                .HasDefaultValue(false);

            builder.Property(x => x.Ativa)
                .HasDefaultValue(true);

            builder.HasOne(x => x.Estabelecimento)
                .WithMany(x => x.TurmasAula)
                .HasForeignKey(x => x.EstabelecimentoId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(x => x.Modalidade)
                .WithMany(x => x.TurmasAula)
                .HasForeignKey(x => x.ModalidadeId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(x => x.Funcionario)
                .WithMany(x => x.TurmasAula)
                .HasForeignKey(x => x.FuncionarioId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(x => x.GradeHorario)
                .WithMany(x => x.TurmasAula)
                .HasForeignKey(x => x.GradeHorarioId)
                .OnDelete(DeleteBehavior.SetNull);
        }
    }

}
