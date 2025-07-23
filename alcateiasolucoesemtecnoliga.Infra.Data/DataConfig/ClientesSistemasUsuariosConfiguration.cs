using alcateiasolucoesemtecnologia.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace alcateiasolucoesemtecnoliga.Infra.Data.DataConfig
{
    public class ClientesSistemasUsuariosConfiguration : IEntityTypeConfiguration<ClienteSistemaUsuarios>
    {
        public void Configure(EntityTypeBuilder<ClienteSistemaUsuarios> builder)
        {
            builder.ToTable(nameof(ClienteSistemaUsuarios));
            builder.HasKey(x=>x.Id);

            builder.HasOne(u => u.ClientesSistema)
                .WithOne(c => c.ClienteSistemaUsuarios)
                .HasForeignKey<ClienteSistemaUsuarios>(u => u.IdClienteSistema).IsRequired();

            builder.HasOne(u => u.Usuarios)
            .WithMany(usr => usr.ClienteSistemaUsuarios)
            .HasForeignKey(u => u.UserId).IsRequired();

        }
    }
}
