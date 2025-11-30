using alcateiasolucoesemtecnologia.Domain.Entities;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace alcateiasolucoesemtecnoliga.Infra.Data.DataConfig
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
                .HasColumnType("varchar(10)")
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

            builder.Property(x => x.Endereço)
             .HasColumnType("varchar(200)")
             .IsRequired();

            //Relacionamentos

            builder.HasOne(u => u.Cargos)
               .WithOne(e => e.Funcionarios)
               .HasForeignKey<Funcionarios>(e => e.CargoId)
               .OnDelete(DeleteBehavior.Restrict); 

            builder.HasOne(u => u.Empresas)
               .WithOne(e => e.Funcionarios)
               .HasForeignKey<Funcionarios>(e => e.EmpresaId)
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
