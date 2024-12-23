using alcateiasolucoesemtecnologia.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace alcateiasolucoesemtecnoliga.Infra.Data.DataConfig
{
    public class ClientesBarbeariaConfiguraration : IEntityTypeConfiguration<ClientesBarbearia>
    {
        public void Configure(EntityTypeBuilder<ClientesBarbearia> builder)
        {
            builder.ToTable(nameof(ClientesBarbearia));
            builder.HasKey(x => x.Id);

            builder.Property(x => x.NomeCliente)
                .HasColumnType("varchar(50)")
                .IsRequired();

            builder.Property(x => x.Contato)
               .HasColumnType("varchar(15)")
               .IsRequired();

            builder.HasOne(cs=>cs.ClientesSistema)
                .WithMany(cb=>cb.ClientesBarbearias)
                .HasForeignKey(cs=>cs.ClientesSistemaId)
                .OnDelete(DeleteBehavior.Cascade);

        }
    }
}
