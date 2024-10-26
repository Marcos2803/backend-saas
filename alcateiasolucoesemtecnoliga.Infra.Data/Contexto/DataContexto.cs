using alcateiasolucoesemtecnoliga.Infra.Data.DataConfig;
using alcateiasolucoesemtecnologia.Domain.Entities;
using alcateiasolucoesemtecnologia.Domain.Entities.Account;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace alcateiasolucoesemtecnoliga.Infra.Data.Contexto
{
    public class DataContexto: IdentityDbContext<Usuarios>
    {
        public DataContexto(DbContextOptions<DataContexto> options):base(options)
        {
                
        }
        public DbSet<Usuarios> usuarios { get; set; }
        public DbSet<TipoConta> TipoConta { get; set; }
        public DbSet<Profiles> Profiles { get; set; }
        public DbSet<LogsError> LogsErrors { get; set; }
        protected override void OnModelCreating(ModelBuilder builder)
        {
            builder.Entity<Usuarios>(new UsuariosConfiguration().Configure);
            builder.Entity<TipoConta>(new TipoContaConfiguration().Configure);
            builder.Entity<Profiles>(new ProfilesConfiguration().Configure);
            builder.Entity<LogsError>(new LogsErrorConfiguration().Configure);
            //builder.Entity<Roles>().HasNoDiscriminator();
            base.OnModelCreating(builder);
        }
    }
}
