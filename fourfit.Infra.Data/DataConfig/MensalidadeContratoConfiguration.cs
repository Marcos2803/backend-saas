using fourfit.Domain.Entities.Contratos;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace fourfit.Infra.Data.DataConfig
{
    public class MensalidadeContratoConfiguration : IEntityTypeConfiguration<MensalidadeContrato>
    {
        public void Configure(EntityTypeBuilder<MensalidadeContrato> builder)
        {
            builder.ToTable("MensalidadeContrato");

            builder.HasKey(x => x.Id);

            builder.Property(x => x.StatusMensalidade).HasConversion<int>().IsRequired();
            builder.Property(x => x.ValorPlano).HasPrecision(18, 2).IsRequired();
            builder.Property(x => x.ValorMatricula).HasPrecision(18, 2).IsRequired();
            builder.Property(x => x.ValorBruto).HasPrecision(18, 2).IsRequired();
            builder.Property(x => x.ValorDescontoBase).HasPrecision(18, 2).IsRequired();
            builder.Property(x => x.ValorDesconto).HasPrecision(18, 2).IsRequired();
            builder.Property(x => x.ValorJuros).HasPrecision(18, 2).IsRequired();
            builder.Property(x => x.ValorMulta).HasPrecision(18, 2).IsRequired();
            builder.Property(x => x.ValorLiquido).HasPrecision(18, 2).IsRequired();
            builder.Property(x => x.ValorAberto).HasPrecision(18, 2).IsRequired();
            builder.Property(x => x.DataCompetencia).IsRequired();
            builder.Property(x => x.DataVencimento).IsRequired();
            builder.Property(x => x.DataEmissao).IsRequired();
            builder.Property(x => x.CriadoEm).IsRequired();

            builder.HasIndex(x => new { x.ContratoAlunoId, x.SequenciaCompetencia })
                .IsUnique()
                .HasDatabaseName("UX_MensalidadeContrato_Contrato_Sequencia");

            builder.HasIndex(x => x.ContaReceberId)
                .IsUnique()
                .HasFilter("[ContaReceberId] IS NOT NULL")
                .HasDatabaseName("UX_MensalidadeContrato_ContaReceberCompat");

            builder.HasOne(x => x.ContratoAluno)
                .WithMany(x => x.Mensalidades)
                .HasForeignKey(x => x.ContratoAlunoId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
