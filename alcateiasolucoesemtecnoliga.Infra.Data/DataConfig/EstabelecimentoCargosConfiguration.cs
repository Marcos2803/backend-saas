using alcateiasolucoesemtecnologia.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace alcateiasolucoesemtecnoliga.Infra.Data.DataConfig
{
    public class EstabelecimentoCargosConfiguration : IEntityTypeConfiguration<UsuarioEstabelecimentoCargosLst>
    {
        public void Configure(EntityTypeBuilder<UsuarioEstabelecimentoCargosLst> builder)
        {
            builder.ToTable(nameof(UsuarioEstabelecimentoCargosLst));

            builder.HasKey(k => k.CargoId);

            builder.Property(p => p.Cargo)
                .HasColumnType("varchar(50)")
                .IsRequired();

            builder.Property(p => p.Descricao)
                .HasColumnType("varchar(200)")
                .IsRequired();

            
        }
    }
}
