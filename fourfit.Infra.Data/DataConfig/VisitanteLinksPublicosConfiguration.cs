using fourfit.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace fourfit.Infra.Data.DataConfig
{
    public class VisitanteLinksPublicosConfiguration : IEntityTypeConfiguration<VisitanteLinkPublico>
    {
        public void Configure(EntityTypeBuilder<VisitanteLinkPublico> builder)
        {
            builder.ToTable("VisitanteLinksPublicos");

            builder.HasKey(x => x.Id);

            builder.Property(x => x.Token)
                .HasColumnType("varchar(80)")
                .IsRequired();

            builder.Property(x => x.OrigemPadrao)
                .HasColumnType("varchar(120)")
                .IsRequired();

            builder.Property(x => x.Ativo)
                .HasColumnType("bit")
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

            builder.HasIndex(x => x.Token)
                .IsUnique();

            builder.HasIndex(x => new { x.EmpresaId, x.EstabelecimentoId, x.Ativo });
        }
    }
}
