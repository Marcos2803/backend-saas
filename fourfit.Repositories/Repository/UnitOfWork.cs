using fourfit.Domain.Entities.Account;
using fourfit.Domain.Intefaces;
using fourfit.Domain.Intefaces.Base;
using fourfit.Domain.Intefaces.Financeiro;
using fourfit.Domain.Intefaces.Partners;
using fourfit.Infra.Data.Contexto;
using fourfit.Repositories.Repository.Financeiro;
using fourfit.Repositories.Repository.Partners;
using fourfit.Repositories.Repository.Base;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore.Storage;

namespace fourfit.Repositories.Repository
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly DataContexto _dataContexto;
        private readonly UserManager<Usuarios> _userManager;
        private readonly SignInManager<Usuarios> _signInManager;
        private readonly RoleManager<IdentityRole> _roleManager;
        private bool _disposed = false;
        private IUsuariosRepository _usuariosRepository;
        private ILogsErrorRepository _logsErrorRepository;
        private IUserManagerRepository _userManagerRepository;
        private IValidatedEmailRepository _validatedEmailRepository;
        private IClientesAcademiaRepository _clientesAcademiaRepository;
        private IClientesSistemaRepository _clientesSistemaRepository;
        private IAgendamentosRepository _agendamentosRepository;
        private IUsuariosTipoServicosRepository _usuariosTipoServicosRepository;
        private IProfilesRepository _profilesRepository;
        private IEmpresasRepository _empresaRepository;
        private IEstabelecimentosRepository _estabelecimentosRepository;
        private IEnderecoEstabelecimentoRepository _enderecoEstabelecimento;
        private IFuncionariosRepository _funcionariosRepository;
        private ICargosRepository _cargosRepository;
        private IModalidadesRepository _modalidadesRepository;
        private IGradeHorarioItemRepository _gradeHorarioItemRepository;
        private IGradeHorarioRepository _gradeHorarioRepository;
        private ITurmaAulaRepository _turmaAulaRepository;
        private IReservaAulaRepository _reservaAulaRepository;
        private ICheckinRepository _checkinRepository;
        private IVisitantesRepository _visitantesRepository;
        private IVisitanteLinkPublicoRepository _visitanteLinkPublicoRepository;
        private IAuthMagicLinkRepository _authMagicLinkRepository;
        private IPlanosAcademiaRepository _planosAcademiaRepository;
        private IPlanoAlunoRepository _planoAlunoRepository;
        private IContratoAlunoRepository _contratoAlunoRepository;
        private ICongelamentoContratoRepository _congelamentoContratoRepository;
        private IMensalidadeContratoRepository _mensalidadeContratoRepository;
        private IPagamentoMensalidadeRepository _pagamentoMensalidadeRepository;
        private IFeedInstitucionalRepository _feedInstitucionalRepository;
        private ITipoUsuarioRepository _tipoUsuarioRepository;
        private ITipoUsuarioContratoRepository _tipoUsuarioContratoRepository;
        private IPartnerIntegrationConfigRepository _partnerIntegrationConfigRepository;
        private IPartnerMemberMappingRepository _partnerMemberMappingRepository;
        private IPartnerClassMappingRepository _partnerClassMappingRepository;
        private IPartnerReservationMappingRepository _partnerReservationMappingRepository;
        private IPartnerCheckinMappingRepository _partnerCheckinMappingRepository;
        private IPartnerWebhookLogRepository _partnerWebhookLogRepository;
        private IPartnerOperationLogRepository _partnerOperationLogRepository;
        private IContaReceberRepository _contaReceberRepository;
        private IRecebimentoRepository _recebimentoRepository;
        private IMovimentoCaixaRepository _movimentoCaixaRepository;
        private IContaPagarRepository _contaPagarRepository;
        private IConfiguracaoFinanceiraEstabelecimentoRepository _configuracaoFinanceiraEstabelecimentoRepository;

        public UnitOfWork(
            DataContexto dataContexto,
            UserManager<Usuarios> userManager,
            SignInManager<Usuarios> signInManager,
            RoleManager<IdentityRole> roleManager)
        {
            _dataContexto = dataContexto;
            _userManager = userManager;
            _signInManager = signInManager;
            _roleManager = roleManager;
        }

        public IUsuariosRepository UsuariosRepository => _usuariosRepository ??= new UsuariosRepository(_userManager, _signInManager);
        public ILogsErrorRepository LogErrorRepository => _logsErrorRepository ??= new LogsErrorRepository(_dataContexto);
        public IUserManagerRepository UserManagerRepository => _userManagerRepository ??= new UserManagerRepository(_roleManager, _userManager);
        public IValidatedEmailRepository ValidatedEmailRepository => _validatedEmailRepository ??= new ValidateEmailRepository(_dataContexto);
        public IClientesAcademiaRepository ClientesAcademiaRepository => _clientesAcademiaRepository ??= new ClientesAcademiaRepository(_dataContexto);
        public IClientesSistemaRepository ClientesSistemaRepository => _clientesSistemaRepository ??= new ClientesSistemaRepository(_dataContexto);
        public IAgendamentosRepository AgendamentosRepository => _agendamentosRepository ??= new AgendamentosRepository(_dataContexto);
        public IUsuariosTipoServicosRepository UsuariosTipoServicosRepository => _usuariosTipoServicosRepository ??= new UsuarioTipoServicosRepository(_dataContexto);
        public IProfilesRepository ProfilesRepository => _profilesRepository ??= new ProfilesRepository(_dataContexto);
        public IEmpresasRepository EmpresasRepository => _empresaRepository ??= new EmpresasRepository(_dataContexto);
        public IEstabelecimentosRepository EstabelecimentosRepository => _estabelecimentosRepository ??= new EstabelecimentosRepository(_dataContexto);
        public IEnderecoEstabelecimentoRepository EnderecoEstabelecimentoRepository => _enderecoEstabelecimento ??= new EnderecoEstabelecimentoRepository(_dataContexto);
        public IFuncionariosRepository FuncionariosRepository => _funcionariosRepository ??= new FuncionariosRepository(_dataContexto);
        public ICargosRepository CargosRepository => _cargosRepository ??= new CargosRepository(_dataContexto);
        public IModalidadesRepository ModalidadesRepository => _modalidadesRepository ??= new ModalidadesRepository(_dataContexto);
        public IGradeHorarioItemRepository GradeHorarioItemRepository => _gradeHorarioItemRepository ??= new GradeHorarioItemRepository(_dataContexto);
        public IGradeHorarioRepository GradeHorarioRepository => _gradeHorarioRepository ??= new GradeHorarioRepository(_dataContexto);
        public ITurmaAulaRepository TurmaAulaRepository => _turmaAulaRepository ??= new TurmaAulaRepository(_dataContexto);
        public IReservaAulaRepository ReservaAulaRepository => _reservaAulaRepository ??= new ReservaAulaRepository(_dataContexto);
        public ICheckinRepository CheckinRepository => _checkinRepository ??= new CheckinRepository(_dataContexto);
        public IVisitantesRepository VisitantesRepository => _visitantesRepository ??= new VisitantesRepository(_dataContexto);
        public IVisitanteLinkPublicoRepository VisitanteLinkPublicoRepository => _visitanteLinkPublicoRepository ??= new VisitanteLinkPublicoRepository(_dataContexto);
        public IAuthMagicLinkRepository AuthMagicLinkRepository => _authMagicLinkRepository ??= new AuthMagicLinkRepository(_dataContexto);
        public IPlanosAcademiaRepository PlanosAcademiaRepository => _planosAcademiaRepository ??= new PlanosAcademiaRepository(_dataContexto);
        public IPlanoAlunoRepository PlanoAlunoRepository => _planoAlunoRepository ??= new PlanoAlunoRepository(_dataContexto);
        public IContratoAlunoRepository ContratoAlunoRepository => _contratoAlunoRepository ??= new ContratoAlunoRepository(_dataContexto);
        public ICongelamentoContratoRepository CongelamentoContratoRepository => _congelamentoContratoRepository ??= new CongelamentoContratoRepository(_dataContexto);
        public IMensalidadeContratoRepository MensalidadeContratoRepository => _mensalidadeContratoRepository ??= new MensalidadeContratoRepository(_dataContexto);
        public IPagamentoMensalidadeRepository PagamentoMensalidadeRepository => _pagamentoMensalidadeRepository ??= new PagamentoMensalidadeRepository(_dataContexto);
        public IFeedInstitucionalRepository FeedInstitucionalRepository => _feedInstitucionalRepository ??= new FeedInstitucionalRepository(_dataContexto);
        public ITipoUsuarioContratoRepository TipoUsuarioContratoRepository => _tipoUsuarioContratoRepository ??= new TipoUsuarioContratoRepository(_dataContexto);
        public ITipoUsuarioRepository TipoUsuarioRepository => _tipoUsuarioRepository ??= new TipoUsuarioRepository(_dataContexto);
        public IPartnerIntegrationConfigRepository PartnerIntegrationConfigRepository => _partnerIntegrationConfigRepository ??= new PartnerIntegrationConfigRepository(_dataContexto);
        public IPartnerMemberMappingRepository PartnerMemberMappingRepository => _partnerMemberMappingRepository ??= new PartnerMemberMappingRepository(_dataContexto);
        public IPartnerClassMappingRepository PartnerClassMappingRepository => _partnerClassMappingRepository ??= new PartnerClassMappingRepository(_dataContexto);
        public IPartnerReservationMappingRepository PartnerReservationMappingRepository => _partnerReservationMappingRepository ??= new PartnerReservationMappingRepository(_dataContexto);
        public IPartnerCheckinMappingRepository PartnerCheckinMappingRepository => _partnerCheckinMappingRepository ??= new PartnerCheckinMappingRepository(_dataContexto);
        public IPartnerWebhookLogRepository PartnerWebhookLogRepository => _partnerWebhookLogRepository ??= new PartnerWebhookLogRepository(_dataContexto);
        public IPartnerOperationLogRepository PartnerOperationLogRepository => _partnerOperationLogRepository ??= new PartnerOperationLogRepository(_dataContexto);
        public IContaReceberRepository ContaReceberRepository => _contaReceberRepository ??= new ContaReceberRepository(_dataContexto);
        public IRecebimentoRepository RecebimentoRepository => _recebimentoRepository ??= new RecebimentoRepository(_dataContexto);
        public IMovimentoCaixaRepository MovimentoCaixaRepository => _movimentoCaixaRepository ??= new MovimentoCaixaRepository(_dataContexto);
        public IContaPagarRepository ContaPagarRepository => _contaPagarRepository ??= new ContaPagarRepository(_dataContexto);
        public IConfiguracaoFinanceiraEstabelecimentoRepository ConfiguracaoFinanceiraEstabelecimentoRepository => _configuracaoFinanceiraEstabelecimentoRepository ??= new ConfiguracaoFinanceiraEstabelecimentoRepository(_dataContexto);

        public IBaseRepository<T> BaseRepository<T>() where T : class
        {
            return new BaseRepository<T>(_dataContexto);
        }

        protected virtual void Dispose(bool disposing)
        {
            if (!_disposed)
            {
                if (disposing)
                {
                    _dataContexto.Dispose();
                }
            }
            _disposed = true;
        }

        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }

        public async Task Save()
        {
            await _dataContexto.SaveChangesAsync();
        }

        public async Task<int> CommitAsync()
        {
            return await _dataContexto.SaveChangesAsync();
        }

        public async Task<IDbContextTransaction> BeginTransactionAsync()
        {
            return await _dataContexto.Database.BeginTransactionAsync();
        }

        public async Task ExecuteInTransactionAsync(Func<Task> operation)
        {
            var strategy = _dataContexto.Database.CreateExecutionStrategy();

            await strategy.ExecuteAsync(
                operation,
                async (_, work, cancellationToken) =>
                {
                    await using var transaction = await _dataContexto.Database.BeginTransactionAsync(cancellationToken);
                    await work();
                    await _dataContexto.SaveChangesAsync(cancellationToken);
                    await transaction.CommitAsync(cancellationToken);
                    return true;
                },
                verifySucceeded: null,
                cancellationToken: CancellationToken.None);
        }

        public async Task<T> ExecuteInTransactionAsync<T>(Func<Task<T>> operation)
        {
            var strategy = _dataContexto.Database.CreateExecutionStrategy();

            return await strategy.ExecuteAsync(
                operation,
                async (_, work, cancellationToken) =>
                {
                    await using var transaction = await _dataContexto.Database.BeginTransactionAsync(cancellationToken);
                    var result = await work();
                    await _dataContexto.SaveChangesAsync(cancellationToken);
                    await transaction.CommitAsync(cancellationToken);
                    return result;
                },
                verifySucceeded: null,
                cancellationToken: CancellationToken.None);
        }
    }
}
