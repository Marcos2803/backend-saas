using fourfit.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace fourfit.Infra.Data.DataConfig
{
    public class FuncionariosConfiguration : IEntityTypeConfiguration<Funcionarios>
    {
        public void Configure(EntityTypeBuilder<Funcionarios> builder)
        {
            builder.ToTable(nameof(Funcionarios));

            builder.HasKey(k => k.Id);

            builder.Property(x => x.NomeFuncionario)
                .HasColumnType("varchar(50)")
                .IsRequired();

            builder.Property(x => x.Rg)
                .HasColumnType("varchar(12)")
                .IsRequired();

            builder.Property(x => x.Cpf_Cnpj)
               .HasColumnType("varchar(20)")
               .IsRequired();

            builder.Property(x => x.Celular)
               .HasColumnType("varchar(15)")
               .IsRequired();

            builder.Property(x => x.Email)
             .HasColumnType("varchar(100)")
             .IsRequired();

            builder.Property(x => x.Endereco)
             .HasColumnName("Endereço")
             .HasColumnType("varchar(200)")
             .IsRequired();

            builder.Property(x => x.Ativo)
                .HasDefaultValue(true);

            builder.HasOne(u => u.Cargos)
               .WithMany(e => e.Funcionarios)
               .HasForeignKey(e => e.CargoId)
               .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(u => u.Empresas)
               .WithMany(e => e.Funcionarios)
               .HasForeignKey(e => e.EmpresaId)
               .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(x => x.Estabelecimentos)
                .WithMany(x => x.Funcionarios)
                .HasForeignKey(x => x.EstabelecimentoId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(u => u.Usuarios)
              .WithOne(e => e.Funcionarios)
              .HasForeignKey<Funcionarios>(e => e.UserId)
              .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
