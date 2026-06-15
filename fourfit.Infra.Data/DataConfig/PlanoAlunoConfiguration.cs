using fourfit.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace fourfit.Infra.Data.DataConfig
{
    public class PlanoAlunoConfiguration : IEntityTypeConfiguration<PlanoAluno>
    {
        public void Configure(EntityTypeBuilder<PlanoAluno> builder)
        {
            builder.ToTable("PlanoAluno");

            builder.HasKey(x => x.Id);

            builder.Property(x => x.ValorPlano)
                .HasPrecision(18, 2)
                .IsRequired();

            builder.Property(x => x.ValorMatricula)
                .HasPrecision(18, 2)
                .IsRequired();

            builder.Property(x => x.Desconto)
                .HasPrecision(18, 2)
                .IsRequired();

            builder.Property(x => x.DataInicio).IsRequired();
            builder.Property(x => x.DataVencimento).IsRequired();
            builder.Property(x => x.StatusPlano).HasConversion<int>().IsRequired();
            builder.Property(x => x.TipoCobranca).HasConversion<int>().IsRequired();
            builder.Property(x => x.DuracaoMeses).IsRequired();
            builder.Property(x => x.DataCriacao).IsRequired();

            builder.HasOne(x => x.AlunoAcademia)
                .WithMany(x => x.PlanosAluno)
                .HasForeignKey(x => x.AlunoAcademiaId)
                .OnDelete(DeleteBehavior.NoAction);

            builder.HasOne(x => x.PlanosAcademia)
                .WithMany(x => x.PlanosAluno)
                .HasForeignKey(x => x.PlanoId)
                .OnDelete(DeleteBehavior.NoAction);
        }
    }
}
