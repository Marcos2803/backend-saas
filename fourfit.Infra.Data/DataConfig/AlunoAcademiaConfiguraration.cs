using fourfit.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace fourfit.Infra.Data.DataConfig
{
    public class AlunoAcademiaConfiguraration : IEntityTypeConfiguration<ClientesAcademia>
    {
        public void Configure(EntityTypeBuilder<ClientesAcademia> builder)
        {
            builder.ToTable(nameof(ClientesAcademia));
            builder.HasKey(x => x.Id);

            builder.Property(x => x.NomeCliente)
                .HasColumnType("varchar(50)")
                .IsRequired();

            builder.Property(x => x.Contato)
               .HasColumnType("varchar(15)")
               .IsRequired();

            builder.Property(x => x.UserId)
                .HasColumnType("nvarchar(450)")
                .IsRequired(false);

            builder.HasOne(x => x.Empresa)
                .WithMany(x => x.ClientesAcademia)
                .HasForeignKey(x => x.EmpresaId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(x => x.Estabelecimento)
                .WithMany(x => x.ClientesAcademia)
                .HasForeignKey(x => x.EstabelecimentoId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(cs=>cs.ClientesSistema)
                .WithMany(cb=>cb.ClientesAcademia)
                .HasForeignKey(cs=>cs.ClientesSistemaId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(x => x.Usuarios)
                .WithOne(x => x.ClientesAcademia)
                .HasForeignKey<ClientesAcademia>(x => x.UserId)
                .OnDelete(DeleteBehavior.Restrict);

        }
    }
}
