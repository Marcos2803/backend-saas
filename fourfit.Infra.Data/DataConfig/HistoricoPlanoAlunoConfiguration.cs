using fourfit.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace fourfit.Infra.Data.DataConfig
{
    public class HistoricoPlanoAlunoConfiguration : IEntityTypeConfiguration<HistoricoPlanoAluno>
    {
        public void Configure(EntityTypeBuilder<HistoricoPlanoAluno> builder)
        {
            builder.ToTable("HistoricoPlanoAluno");

            builder.HasKey(x => x.Id);

            builder.Property(x => x.Acao)
                .HasColumnType("varchar(60)")
                .IsRequired();

            builder.Property(x => x.Observacao)
                .HasColumnType("varchar(250)")
                .IsRequired(false);

            builder.Property(x => x.Data).IsRequired();

            builder.HasOne(x => x.PlanoAluno)
                .WithMany(x => x.Historicos)
                .HasForeignKey(x => x.PlanoAlunoId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
