using alcateiasolucoesemtecnoliga.Infra.Data.DataConfig;
using alcateiasolucoesemtecnologia.Domain.Entities;
using alcateiasolucoesemtecnologia.Domain.Entities.Account;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace alcateiasolucoesemtecnoliga.Infra.Data.Contexto
{
    public class DataContexto : IdentityDbContext<Usuarios>
    {
        public DataContexto(DbContextOptions<DataContexto> options) : base(options)
        {

        }
        public DbSet<Usuarios> Usuarios { get; set; }
        public DbSet<AvatarCliente> AvatarCliente { get; set; }
        public DbSet<TipoConta> TipoConta { get; set; }
        public DbSet<Profiles> Profiles { get; set; }
        public DbSet<LogsError> LogsErrors { get; set; }
        public DbSet<ClientesBarbearia> Clientes { get; set; }
        public DbSet<ClientesSistema> ClientesSistemas { get; set; }
        public DbSet<ClientesEnderecos> ClientesEnderecos { get; set; }
        public DbSet<StatusAgendamento> StatusAgendamento { get; set; }
        public DbSet<TipoServicos> TipoServicos { get; set; }
        public DbSet<Agendamentos> Agendamentos { get; set; }
        public DbSet<ProfilesResultado> ProfilesResultados { get; set; }
        public DbSet<ClientesBlobs> ClientesBlobs { get; set; }
        public DbSet<TipoBlobs> TipoBlobs { get; set; }
        public DbSet<Generos> Generos { get; set; }
        public DbSet<ClientesSistemasResultados> ClientesSistemasResultados { get; set; }
        public DbSet<ClienteSistemaResultadoDashboards> ClienteSistemaResultadoDashboards { get; set; }
        public DbSet<Empresas> Empresas { get; set; }
        public DbSet<Estabelecimentos> Estabelecimentos { get; set; }
        public DbSet<EnderecoEstabelecimentos> EnderecoEstabelecimentos { get; set; }
        public DbSet<UsuarioEstabelecimentoCargosLst> UsuarioEstabelecimentoCargosLst { get; set; }
        public DbSet<UsuarioEstabelecimento> UsuarioEstabelecimentos { get; set; }
        public DbSet<Funcionarios> Funcionarios { get; set; }  
        public DbSet<Cargos> Cargos { get; set; }
        public DbSet<TipoUsuario> TipoUsuario { get; set; }
        public DbSet<TipoUsuarioContrato> TipoUsuarioContrato { get; set; }
        public DbSet<FuncionarioServicos> FuncionarioServicos { get; set; }
        public DbSet<ServicosPc> ServicosPc { get; set; }
        public DbSet<ServicosEstalecimentos> ServicosEstalecimentos { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            builder.Entity<Usuarios>(new UsuariosConfiguration().Configure);
            builder.Entity<TipoConta>(new TipoContaConfiguration().Configure);
            builder.Entity<Profiles>(new ProfilesConfiguration().Configure);
            builder.Entity<LogsError>(new LogsErrorConfiguration().Configure);
            builder.Entity<ClientesBarbearia>(new ClientesBarbeariaConfiguraration().Configure);
            builder.Entity<ClientesSistema>(new ClientesSistemaConfiguration().Configure);
            builder.Entity<Agendamentos>(new AgendamentosConfiguration().Configure);
            builder.Entity<StatusAgendamento>(new StatusAgendamentosConfiguration().Configure);
            builder.Entity<TipoConta>(new TipoContaConfiguration().Configure);
            builder.Entity<ClientesEnderecos>(new ClientesEnderecosConfiguration().Configure);
            builder.Entity<ClientesBlobs>(new ClientesBlobsConfiguration().Configure);
            builder.Entity<TipoBlobs>(new TipoBlobsConfiguration().Configure);
            builder.Entity<Generos>(new GenerosConfiguration().Configure);
            builder.Entity<ClienteSistemaUsuarios>(new ClientesSistemasUsuariosConfiguration().Configure);
            builder.Entity<ClienteSistemaFinanceiro>(new ClienteSistemaFinanceiroConfiguration().Configure);
            builder.Entity<Empresas>(new EmpresaConfiguration().Configure);
            builder.Entity<Estabelecimentos>(new EstabelecimentosConfiguration().Configure);
            builder.Entity<UsuarioEstabelecimento>(new UsuarioEstabelecimentoConfiguration().Configure);
            builder.Entity<UsuarioEstabelecimentoCargosLst>(new EstabelecimentoCargosConfiguration().Configure);
            builder.Entity<Funcionarios>(new FuncionariosConfiguration().Configure);
            builder.Entity<TipoUsuario>(new TipoUsuarioConfiguration().Configure);
            builder.Entity<TipoUsuarioContrato>(new TipoUsuarioContratoConfiguration().Configure);
            builder.Entity<EnderecoEstabelecimentos>(new EnderecoEstabelecimentosConfiguration().Configure);
            builder.Entity<FuncionarioServicos>(new FuncionarioServicoConfiguration().Configure);
            builder.Entity<ServicosPc>(new ServicosPcConfiguration().Configure);
            builder.Entity<ServicosEstalecimentos>(new ServicoEstabelecimentosConfiguration().Configure);
            builder.Entity<ClienteSistemaResultadoDashboards>().HasNoKey();
            builder.Entity<Roles>().HasNoDiscriminator();
            builder.Entity<AvatarCliente>().ToView(null);
            base.OnModelCreating(builder);
        }
    }
}
