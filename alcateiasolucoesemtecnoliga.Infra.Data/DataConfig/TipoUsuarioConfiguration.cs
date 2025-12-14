using alcateiasolucoesemtecnologia.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace alcateiasolucoesemtecnoliga.Infra.Data.DataConfig
{
    public class TipoUsuarioConfiguration : IEntityTypeConfiguration<TipoUsuario>
    {
        public void Configure(EntityTypeBuilder<TipoUsuario> builder)
        {
            builder.ToTable(nameof(TipoUsuario));

            builder.HasKey(x => x.Id);

            builder.HasOne(x=>x.TipoUsuarioContrato)
                .WithMany(x=>x.TipoUsuarios)
                .HasForeignKey(x=>x.IdTipoUsuarioContrato);

            builder.HasOne(x => x.Usuarios)
                .WithMany(x => x.TipoUsuario)
                .HasForeignKey(x => x.UserId);
        }
    }
}
