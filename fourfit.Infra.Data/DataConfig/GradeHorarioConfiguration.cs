using fourfit.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace fourfit.Infra.Data.DataConfig
{
    public class GradeHorarioConfiguration : IEntityTypeConfiguration<GradeHorario>
    {
        public void Configure(EntityTypeBuilder<GradeHorario> builder)
        {
            builder.ToTable(nameof(GradeHorario));

            builder.HasKey(x => x.Id);

            builder.Property(x => x.Id)
                .ValueGeneratedOnAdd();

            builder.Property(x => x.Titulo)
                .HasColumnType("varchar(120)")
                .IsRequired();

            builder.Property(x => x.Descricao)
                .HasColumnType("varchar(300)");

            builder.Property(x => x.DataInicioVigencia)
                .HasColumnType("date")
                .IsRequired();

            builder.Property(x => x.DataFimVigencia)
                .HasColumnType("date");

            builder.Property(x => x.CapacidadeMaxima)
                .IsRequired();

            builder.Property(x => x.PermiteListaEspera)
                .HasDefaultValue(false);

            builder.Property(x => x.Ativa)
                .HasDefaultValue(true);

            builder.HasOne(x => x.Estabelecimento)
                .WithMany()
                .HasForeignKey(x => x.EstabelecimentoId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(x => x.Modalidade)
                .WithMany()
                .HasForeignKey(x => x.ModalidadeId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(x => x.Funcionario)
                .WithMany()
                .HasForeignKey(x => x.FuncionarioId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasMany(x => x.HorariosSemana)
                .WithOne(x => x.GradeHorario)
                .HasForeignKey(x => x.GradeHorarioId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasMany(x => x.TurmasAula)
                .WithOne(x => x.GradeHorario)
                .HasForeignKey(x => x.GradeHorarioId)
                .OnDelete(DeleteBehavior.SetNull);
        }
    }
}
