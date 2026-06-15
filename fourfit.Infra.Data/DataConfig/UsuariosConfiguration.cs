
using fourfit.Domain.Entities.Account;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace fourfit.Infra.Data.DataConfig
{
    public class UsuariosConfiguration : IEntityTypeConfiguration<Usuarios>
    {
        public void Configure(EntityTypeBuilder<Usuarios> builder)
        {
            builder.ToTable(nameof(Usuarios));
            builder.Property(x => x.Email)
                .HasColumnType("varchar(100)")
                .IsRequired();

            builder.Property(x => x.PrimeiroNome)
                .HasColumnType("varchar(100)")
                .IsRequired();

            builder.Property(x => x.UltimoNome)
               .HasColumnType("varchar(100)")
               .IsRequired();

            builder.Property(x => x.EmpresaId)
                .IsRequired(false);

            builder.Property(x => x.EstabelecimentoId)
                .IsRequired(false);

            builder.HasOne(x => x.TipoConta)
           .WithMany(x => x.Usuarios)
           .HasForeignKey(x => x.TipoContaId);

            builder.HasOne(g => g.Generos)
                .WithMany(u => u.Usuarios)
                .HasForeignKey(u => u.GenerosId)
                .OnDelete(DeleteBehavior.SetNull) ;


        }
    }
}
