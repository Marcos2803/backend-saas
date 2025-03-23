using alcateiasolucoesemtecnologia.Domain.Entities.Account;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace alcateiasolucoesemtecnoliga.Infra.Data.DataConfig
{
    public class ProfilesConfiguration : IEntityTypeConfiguration<Profiles>
    {
        public void Configure(EntityTypeBuilder<Profiles> builder)
        {
            builder.ToTable(nameof(Profiles));
            builder.HasKey(p => p.Id);

            builder.Property(p => p.CaminhoAvatar)
              .HasColumnType("varchar(255)");


            builder.HasOne(p => p.ClientesBlobs)
              .WithMany(u => u.Profiles)
              .HasForeignKey(p => p.BlobId) // FK em Profiles
              .IsRequired(false)
              .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(p => p.Usuarios)
              .WithMany(u => u.Profiles)
              .HasForeignKey(p => p.UserId) // FK em Profiles
              .IsRequired(false)
              .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(r => r.Roles)
              .WithMany(p => p.Profiles)
              .HasForeignKey(r => r.RoleId)
              .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(r => r.ClientesEnderecos)
             .WithMany(p => p.Profiles)
             .HasForeignKey(r => r.EnderecoId)
             .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(r => r.Generos)
            .WithMany(p => p.Profiles)
            .HasForeignKey(r => r.GenerosId)
            .OnDelete(DeleteBehavior.SetNull);

        }
    }
}
