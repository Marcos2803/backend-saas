using fourfit.Domain.Entities.Contratos;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace fourfit.Infra.Data.DataConfig
{
    public class ContratoAlunoConfiguration : IEntityTypeConfiguration<ContratoAluno>
    {
        public void Configure(EntityTypeBuilder<ContratoAluno> builder)
        {
            builder.ToTable("ContratoAluno");

            builder.HasKey(x => x.Id);

            builder.Property(x => x.StatusContrato).HasConversion<int>().IsRequired();
            builder.Property(x => x.TipoCobranca).HasConversion<int>().IsRequired();
            builder.Property(x => x.ValorPlano).HasPrecision(18, 2).IsRequired();
            builder.Property(x => x.ValorMatricula).HasPrecision(18, 2).IsRequired();
            builder.Property(x => x.Desconto).HasPrecision(18, 2).IsRequired();
            builder.Property(x => x.DataInicio).IsRequired();
            builder.Property(x => x.DataFimVigencia).IsRequired();
            builder.Property(x => x.DuracaoMeses).IsRequired();
            builder.Property(x => x.CriadoEm).IsRequired();

            builder.HasIndex(x => new { x.ClienteAcademiaId, x.EmpresaId, x.EstabelecimentoId })
                .IsUnique()
                .HasFilter("[StatusContrato] = 2")
                .HasDatabaseName("UX_ContratoAluno_AtivoPorContexto");

            builder.HasIndex(x => x.PlanoAlunoId)
                .IsUnique()
                .HasFilter("[PlanoAlunoId] IS NOT NULL")
                .HasDatabaseName("UX_ContratoAluno_PlanoAlunoCompat");

            builder.HasOne(x => x.ClienteAcademia)
                .WithMany()
                .HasForeignKey(x => x.ClienteAcademiaId)
                .OnDelete(DeleteBehavior.NoAction);

            builder.HasOne(x => x.Plano)
                .WithMany()
                .HasForeignKey(x => x.PlanoId)
                .OnDelete(DeleteBehavior.NoAction);

            builder.HasOne(x => x.PlanoAlunoCompatibilidade)
                .WithMany()
                .HasForeignKey(x => x.PlanoAlunoId)
                .OnDelete(DeleteBehavior.NoAction);
        }
    }
}
