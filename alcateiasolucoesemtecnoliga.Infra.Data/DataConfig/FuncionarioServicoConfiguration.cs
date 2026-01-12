using alcateiasolucoesemtecnologia.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace alcateiasolucoesemtecnoliga.Infra.Data.DataConfig
{
    public class FuncionarioServicoConfiguration : IEntityTypeConfiguration<FuncionarioServicos>
    {
        public void Configure(EntityTypeBuilder<FuncionarioServicos> builder)
        {
            builder.ToTable("FuncionarioServicos");

            builder.HasKey(fs => fs.Id);

            builder.Property(fs => fs.Preco)
                .IsRequired()
                .HasColumnType("decimal(18,2)");

            builder.Property(fs => fs.Duracao)
                .IsRequired();

            builder.HasOne(fs => fs.Funcionarios)
                .WithMany(f => f.FuncionarioServicos)
                .HasForeignKey(fs => fs.FuncionarioId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(fs => fs.Servicos)
                .WithMany(s => s.FuncionarioServicos)
                .HasForeignKey(fs => fs.ServicoId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
