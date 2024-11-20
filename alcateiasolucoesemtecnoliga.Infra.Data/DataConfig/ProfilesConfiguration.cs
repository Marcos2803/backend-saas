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

           
            builder.Property(p => p.Avatar)
                   .HasColumnType("varbinary(max)");

            builder.HasOne(p => p.Usuarios)
              .WithMany(u => u.Profiles)
              .HasForeignKey(p => p.UserId) // FK em Profiles
              .IsRequired(false)
              .OnDelete(DeleteBehavior.Cascade);

            //builder.HasOne(p => p.Roles)
            //  .WithMany(r => r.Profiles)
            //  .HasPrincipalKey(p=>p.Id)
            //  .OnDelete(DeleteBehavior.Cascade);

        }
    }
}
