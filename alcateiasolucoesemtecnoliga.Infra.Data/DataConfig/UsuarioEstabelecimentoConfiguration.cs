using alcateiasolucoesemtecnologia.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace alcateiasolucoesemtecnoliga.Infra.Data.DataConfig
{
    public class UsuarioEstabelecimentoConfiguration : IEntityTypeConfiguration<UsuarioEstabelecimento>
    {
        public void Configure(EntityTypeBuilder<UsuarioEstabelecimento> builder)
        {
            builder.ToTable(nameof(UsuarioEstabelecimento));

            builder.HasKey(k => k.UsuarioEstabelecimentoId);

            builder.HasOne(x => x.Estabelecimentos)
                .WithMany(u => u.UsuarioEstabelecimentos)
                .HasForeignKey(x => x.EstabelecimentoId);

            builder.HasOne(u => u.Usuarios)
                .WithMany(e => e.UsuarioEstabelecimentos)
                .HasForeignKey(e => e.UsuarioId);

            builder.HasOne(c => c.UsuarioEstabelecimentoCargosLst)
                .WithOne(x => x.UsuarioEstabelecimento)
                .HasForeignKey<UsuarioEstabelecimento>(x => x.CargoId);

        }
    }
}
