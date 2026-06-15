using fourfit.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace fourfbit.Infra.Data.DataConfig
{
    public class FeedInstitucionalItemConfiguration : IEntityTypeConfiguration<FeedInstitucionalItem>
    {
        public void Configure(EntityTypeBuilder<FeedInstitucionalItem> builder)
        {
            builder.ToTable("FeedInstitucionalItem");

            builder.HasKey(x => x.Id);

            builder.Property(x => x.Categoria)
                .HasMaxLength(40)
                .IsRequired();

            builder.Property(x => x.Titulo)
                .HasMaxLength(160)
                .IsRequired();

            builder.Property(x => x.Conteudo)
                .HasMaxLength(2000)
                .IsRequired();

            builder.Property(x => x.AutorNome)
                .HasMaxLength(120)
                .IsRequired();

            builder.Property(x => x.ImagemUrl)
                .HasMaxLength(500);

            builder.Property(x => x.DataPublicacao)
                .HasColumnType("datetime2")
                .IsRequired();

            builder.Property(x => x.Ativo)
                .HasDefaultValue(true)
                .IsRequired();

            builder.HasIndex(x => new
            {
                x.EmpresaId,
                x.EstabelecimentoId,
                x.Ativo,
                x.DataPublicacao
            });

            builder.HasOne(x => x.Estabelecimento)
                .WithMany()
                .HasForeignKey(x => x.EstabelecimentoId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
