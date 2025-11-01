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

        }
    }
}
