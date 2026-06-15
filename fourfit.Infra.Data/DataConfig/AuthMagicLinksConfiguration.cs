using fourfit.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace fourfit.Infra.Data.DataConfig
{
    public class AuthMagicLinksConfiguration : IEntityTypeConfiguration<AuthMagicLink>
    {
        public void Configure(EntityTypeBuilder<AuthMagicLink> builder)
        {
            builder.ToTable("AuthMagicLinks");

            builder.HasKey(x => x.Id);

            builder.Property(x => x.UserId)
                .HasColumnType("nvarchar(450)")
                .IsRequired();

            builder.Property(x => x.EmailSnapshot)
                .HasColumnType("varchar(160)")
                .IsRequired();

            builder.Property(x => x.Purpose)
                .HasConversion<int>()
                .IsRequired();

            builder.Property(x => x.TokenHash)
                .HasColumnType("varchar(128)")
                .IsRequired();

            builder.Property(x => x.RedirectPath)
                .HasColumnType("varchar(300)")
                .IsRequired();

            builder.Property(x => x.CreatedByIp)
                .HasColumnType("varchar(64)");

            builder.Property(x => x.ConsumedByIp)
                .HasColumnType("varchar(64)");

            builder.Property(x => x.UserAgent)
                .HasColumnType("varchar(300)");

            builder.Property(x => x.CreatedAt).IsRequired();
            builder.Property(x => x.ExpiresAt).IsRequired();

            builder.HasOne(x => x.Usuario)
                .WithMany()
                .HasForeignKey(x => x.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(x => x.Visitante)
                .WithMany()
                .HasForeignKey(x => x.VisitanteId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasIndex(x => x.TokenHash)
                .IsUnique();

            builder.HasIndex(x => new { x.UserId, x.Purpose, x.ConsumedAt });
            builder.HasIndex(x => x.VisitanteId);
        }
    }
}
