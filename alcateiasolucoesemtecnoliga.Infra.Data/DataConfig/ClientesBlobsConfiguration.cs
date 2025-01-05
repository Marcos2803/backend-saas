using alcateiasolucoesemtecnologia.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace alcateiasolucoesemtecnoliga.Infra.Data.DataConfig
{
    public class ClientesBlobsConfiguration : IEntityTypeConfiguration<ClientesBlobs>
    {
        public void Configure(EntityTypeBuilder<ClientesBlobs> builder)
        {
           builder.ToTable(nameof(ClientesBlobs));

            builder.HasKey(c => c.Id);

            builder.HasOne(t=>t.TipoBlobs)
                .WithMany(c=>c.ClientesBlobs)
                .HasForeignKey(t => t.TipoBlobsId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
