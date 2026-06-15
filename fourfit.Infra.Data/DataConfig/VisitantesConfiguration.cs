using fourfit.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace fourfit.Infra.Data.DataConfig
{
    public class VisitantesConfiguration : IEntityTypeConfiguration<Visitante>
    {
        public void Configure(EntityTypeBuilder<Visitante> builder)
        {
            builder.ToTable("Visitantes");

            builder.HasKey(x => x.Id);

            builder.Property(x => x.Nome)
                .HasColumnType("varchar(160)")
                .IsRequired();

            builder.Property(x => x.Telefone)
                .HasColumnType("varchar(30)")
                .IsRequired();

            builder.Property(x => x.Email)
                .HasColumnType("varchar(160)");

            builder.Property(x => x.Documento)
                .HasColumnType("varchar(30)");

            builder.Property(x => x.Origem)
                .HasColumnType("varchar(120)")
                .IsRequired();

            builder.Property(x => x.Observacao)
                .HasColumnType("varchar(1000)");

            builder.Property(x => x.TelefoneNormalizado)
                .HasColumnType("varchar(20)")
                .IsRequired();

            builder.Property(x => x.EmailNormalizado)
                .HasColumnType("varchar(160)");

            builder.Property(x => x.DocumentoNormalizado)
                .HasColumnType("varchar(20)");

            builder.Property(x => x.Status)
                .HasConversion<int>()
                .IsRequired();

            builder.Property(x => x.CanalCaptacao)
                .HasConversion<int>()
                .IsRequired();

            builder.Property(x => x.DataCriacao).IsRequired();

            builder.HasOne(x => x.Empresa)
                .WithMany()
                .HasForeignKey(x => x.EmpresaId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(x => x.Estabelecimento)
                .WithMany()
                .HasForeignKey(x => x.EstabelecimentoId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(x => x.ResponsavelComercial)
                .WithMany()
                .HasForeignKey(x => x.ResponsavelComercialId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(x => x.Usuario)
                .WithMany()
                .HasForeignKey(x => x.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(x => x.ClienteAcademia)
                .WithMany()
                .HasForeignKey(x => x.ClienteAcademiaId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(x => x.PlanoAluno)
                .WithMany()
                .HasForeignKey(x => x.PlanoAlunoId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasIndex(x => new { x.EmpresaId, x.EstabelecimentoId, x.Status });
            builder.HasIndex(x => new { x.EmpresaId, x.TelefoneNormalizado });
            builder.HasIndex(x => new { x.EmpresaId, x.EmailNormalizado });
            builder.HasIndex(x => new { x.EmpresaId, x.DocumentoNormalizado });
        }
    }
}
