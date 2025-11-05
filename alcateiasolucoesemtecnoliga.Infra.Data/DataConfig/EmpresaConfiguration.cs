using alcateiasolucoesemtecnologia.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace alcateiasolucoesemtecnoliga.Infra.Data.DataConfig
{
    public class EmpresaConfiguration : IEntityTypeConfiguration<Empresas>
    {
        public void Configure(EntityTypeBuilder<Empresas> builder)
        {
            builder.ToTable(nameof(Empresas));

            builder.HasKey(x => x.EmpresaId);

            builder.Property(x => x.RazaoSocial)
                .HasColumnType("varchar(50)")
                .IsRequired();

            builder.Property(x => x.ProprietarioNome)
               .HasColumnType("varchar(50)")
               .IsRequired();

                builder.Property(x => x.CNPJ)
               .HasColumnType("varchar(18)")
               .IsRequired();

            builder.Property(x => x.Telefone)
              .HasColumnType("varchar(15)")
              .IsRequired();

            builder.Property(x => x.Email)
              .HasColumnType("varchar(50)")
              .IsRequired();

            builder.HasMany(et => et.Estabelecimentos)
                .WithOne(e => e.Empresas)
                .HasForeignKey(et => et.EmpresaId);

            builder.HasOne(u => u.Usuarios)
                .WithOne(e => e.Empresas)
                .HasForeignKey<Empresas>(e => e.UserId);
          

        }
    }
}
