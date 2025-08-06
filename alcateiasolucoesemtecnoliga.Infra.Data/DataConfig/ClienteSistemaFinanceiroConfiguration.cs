using alcateiasolucoesemtecnologia.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace alcateiasolucoesemtecnoliga.Infra.Data.DataConfig
{
    public class ClienteSistemaFinanceiroConfiguration : IEntityTypeConfiguration<ClienteSistemaFinanceiro>
    {
        public void Configure(EntityTypeBuilder<ClienteSistemaFinanceiro> builder)
        {
           builder.ToTable(nameof(ClienteSistemaFinanceiro));
            builder.HasKey(k => k.Id);

            builder.HasOne(t=>t.TipoConta)
                .WithMany(c=>c.ClienteSistemaFinanceiros)
                .HasForeignKey(c=>c.IdTipoConta)
                .IsRequired();

            builder.HasOne(c=>c.ClientesSistema)
                .WithMany(cf=>cf.ClienteSistemaFinanceiros)
                .HasForeignKey(cf=>cf.IdClienteSistema)
                .IsRequired();
                
        }
    }
}
