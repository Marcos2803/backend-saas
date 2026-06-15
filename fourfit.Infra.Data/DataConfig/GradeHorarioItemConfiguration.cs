using fourfit.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace fourfit.Infra.Data.DataConfig
{
    public class GradeHorarioItemConfiguration : IEntityTypeConfiguration<GradeHorarioItem>
    {
        public void Configure(EntityTypeBuilder<GradeHorarioItem> builder)
        {
            builder.ToTable(nameof(GradeHorarioItem));

            builder.HasKey(x => x.Id);

            builder.Property(x => x.Id)
                .ValueGeneratedOnAdd();

            builder.Property(x => x.Titulo)
                .HasColumnType("varchar(120)")
                .IsRequired();

            builder.Property(x => x.Descricao)
                .HasColumnType("varchar(300)");

            builder.Property(x => x.HoraInicio)
                .HasColumnType("time");

            builder.Property(x => x.HoraFim)
                .HasColumnType("time");

            builder.Property(x => x.DataInicioVigencia)
                .HasColumnType("date");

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
        }
    }
}
