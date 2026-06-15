using fourfit.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace fourfit.Infra.Data.DataConfig
{
    public class GradeHorarioDiaSemanaConfiguration : IEntityTypeConfiguration<GradeHorarioDiaSemana>
    {
        public void Configure(EntityTypeBuilder<GradeHorarioDiaSemana> builder)
        {
            builder.ToTable(nameof(GradeHorarioDiaSemana));

            builder.HasKey(x => x.Id);

            builder.Property(x => x.Id)
                .ValueGeneratedOnAdd();

            builder.Property(x => x.DiaSemana)
                .IsRequired();

            builder.Property(x => x.HoraInicio)
                .HasColumnType("time")
                .IsRequired();

            builder.Property(x => x.HoraFim)
                .HasColumnType("time")
                .IsRequired();

            builder.Property(x => x.Ativo)
                .HasDefaultValue(true);
        }
    }
}
