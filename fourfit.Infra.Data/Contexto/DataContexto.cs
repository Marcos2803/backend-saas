using fourfbit.Infra.Data.DataConfig;
using fourfit.Domain.Entities;
using fourfit.Domain.Entities.Account;
using fourfit.Domain.Entities.Contratos;
using fourfit.Domain.Entities.Financeiro;
using fourfit.Domain.Entities.Generics;
using fourfit.Domain.Entities.Partners;
using fourfit.Infra.Data.DataConfig;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace fourfit.Infra.Data.Contexto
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
        public DbSet<ClientesAcademia> ClientesAcademia { get; set; }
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
        public DbSet<Modalidades> Modalidades { get; set; }
        public DbSet<GradeHorarioItem> GradeHorarioItens { get; set; }
        public DbSet<GradeHorario> GradeHorarios { get; set; }
        public DbSet<GradeHorarioDiaSemana> GradeHorarioDiaSemana { get; set; }
        public DbSet<TurmaAula> TurmasAula { get; set; }
        public DbSet<ReservaAula> ReservasAula { get; set; }
        public DbSet<Checkin> Checkins { get; set; }
        public DbSet<Visitante> Visitantes { get; set; }
        public DbSet<VisitanteLinkPublico> VisitanteLinksPublicos { get; set; }
        public DbSet<AuthMagicLink> AuthMagicLinks { get; set; }
        public DbSet<PlanosAcademia> PlanosAcademia { get; set; }
        public DbSet<PlanoAluno> PlanoAluno { get; set; }
        public DbSet<HistoricoPlanoAluno> HistoricoPlanoAluno { get; set; }
        public DbSet<ContratoAluno> ContratosAluno { get; set; }
        public DbSet<HistoricoContrato> HistoricosContrato { get; set; }
        public DbSet<CongelamentoContrato> CongelamentosContrato { get; set; }
        public DbSet<MensalidadeContrato> MensalidadesContrato { get; set; }
        public DbSet<PagamentoMensalidade> PagamentosMensalidade { get; set; }
        public DbSet<FeedInstitucionalItem> FeedInstitucionalItems { get; set; }
        public DbSet<PartnerIntegrationConfig> PartnerIntegrationConfigs { get; set; }
        public DbSet<PartnerMemberMapping> PartnerMemberMappings { get; set; }
        public DbSet<PartnerClassMapping> PartnerClassMappings { get; set; }
        public DbSet<PartnerReservationMapping> PartnerReservationMappings { get; set; }
        public DbSet<PartnerCheckinMapping> PartnerCheckinMappings { get; set; }
        public DbSet<PartnerWebhookLog> PartnerWebhookLogs { get; set; }
        public DbSet<PartnerOperationLog> PartnerOperationLogs { get; set; }
        public DbSet<ContaReceber> ContasReceber { get; set; }
        public DbSet<Recebimento> Recebimentos { get; set; }
        public DbSet<MovimentoCaixa> MovimentosCaixa { get; set; }
        public DbSet<ContaPagar> ContasPagar { get; set; }
        public DbSet<ConfiguracaoFinanceiraEstabelecimento> ConfiguracoesFinanceirasEstabelecimento { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            builder.Entity<Usuarios>(new UsuariosConfiguration().Configure);
            builder.Entity<TipoConta>(new TipoContaConfiguration().Configure);
            builder.Entity<Profiles>(new ProfilesConfiguration().Configure);
            builder.Entity<LogsError>(new LogsErrorConfiguration().Configure);
            builder.Entity<ClientesAcademia>(new AlunoAcademiaConfiguraration().Configure);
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
            builder.Entity<Cargos>(new CargosConfiguration().Configure);
            builder.Entity<Funcionarios>(new FuncionariosConfiguration().Configure);
            builder.Entity<TipoUsuario>(new TipoUsuarioConfiguration().Configure);
            builder.Entity<TipoUsuarioContrato>(new TipoUsuarioContratoConfiguration().Configure);
            builder.Entity<EnderecoEstabelecimentos>(new EnderecoEstabelecimentosConfiguration().Configure);
            builder.Entity<FuncionarioServicos>(new FuncionarioServicoConfiguration().Configure);
            builder.Entity<ServicosPc>(new ServicosPcConfiguration().Configure);
            builder.Entity<ServicosEstalecimentos>(new ServicoEstabelecimentosConfiguration().Configure);
            builder.Entity<Modalidades>(new ModalidadesConfiguration().Configure);
            builder.Entity<GradeHorarioItem>(new GradeHorarioItemConfiguration().Configure);
            builder.Entity<GradeHorario>(new GradeHorarioConfiguration().Configure);
            builder.Entity<GradeHorarioDiaSemana>(new GradeHorarioDiaSemanaConfiguration().Configure);
            builder.Entity<TurmaAula>(new TurmaAulaConfiguration().Configure);
            builder.Entity<ReservaAula>(new ReservaAulaConfiguration().Configure);
            builder.Entity<Checkin>(new CheckinConfiguration().Configure);
            builder.Entity<Visitante>(new VisitantesConfiguration().Configure);
            builder.Entity<VisitanteLinkPublico>(new VisitanteLinksPublicosConfiguration().Configure);
            builder.Entity<AuthMagicLink>(new AuthMagicLinksConfiguration().Configure);
            builder.Entity<PlanosAcademia>(new PlanosAcademiaConfiguration().Configure);
            builder.Entity<PlanoAluno>(new PlanoAlunoConfiguration().Configure);
            builder.Entity<HistoricoPlanoAluno>(new HistoricoPlanoAlunoConfiguration().Configure);
            builder.Entity<ContratoAluno>(new ContratoAlunoConfiguration().Configure);
            builder.Entity<HistoricoContrato>(new HistoricoContratoConfiguration().Configure);
            builder.Entity<CongelamentoContrato>(new CongelamentoContratoConfiguration().Configure);
            builder.Entity<MensalidadeContrato>(new MensalidadeContratoConfiguration().Configure);
            builder.Entity<PagamentoMensalidade>(new PagamentoMensalidadeConfiguration().Configure);
            builder.Entity<FeedInstitucionalItem>(new FeedInstitucionalItemConfiguration().Configure);
            builder.Entity<PartnerIntegrationConfig>(new PartnerIntegrationConfigConfiguration().Configure);
            builder.Entity<PartnerMemberMapping>(new PartnerMemberMappingConfiguration().Configure);
            builder.Entity<PartnerClassMapping>(new PartnerClassMappingConfiguration().Configure);
            builder.Entity<PartnerReservationMapping>(new PartnerReservationMappingConfiguration().Configure);
            builder.Entity<PartnerCheckinMapping>(new PartnerCheckinMappingConfiguration().Configure);
            builder.Entity<PartnerWebhookLog>(new PartnerWebhookLogConfiguration().Configure);
            builder.Entity<PartnerOperationLog>(new PartnerOperationLogConfiguration().Configure);
            builder.Entity<ContaReceber>(new ContaReceberConfiguration().Configure);
            builder.Entity<Recebimento>(new RecebimentoConfiguration().Configure);
            builder.Entity<MovimentoCaixa>(new MovimentoCaixaConfiguration().Configure);
            builder.Entity<ContaPagar>(new ContaPagarConfiguration().Configure);
            builder.Entity<ConfiguracaoFinanceiraEstabelecimento>(new ConfiguracaoFinanceiraEstabelecimentoConfiguration().Configure);
            builder.Entity<ClienteSistemaResultadoDashboards>().HasNoKey();
            builder.Entity<Roles>().HasNoDiscriminator();
            builder.Entity<AvatarCliente>().ToView(null);
            base.OnModelCreating(builder);
        }
    }
}
