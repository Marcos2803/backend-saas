using fourfit.Domain.Intefaces.Base;
using fourfit.Domain.Intefaces.Financeiro;
using fourfit.Domain.Intefaces.Partners;
using Microsoft.EntityFrameworkCore.Storage;

namespace fourfit.Domain.Intefaces
{
    public interface IUnitOfWork : IDisposable
    {
        IBaseRepository<T> BaseRepository<T>() where T : class;
        IUsuariosRepository UsuariosRepository { get; }
        ILogsErrorRepository LogErrorRepository { get; }
        IUserManagerRepository UserManagerRepository { get; }
        IValidatedEmailRepository ValidatedEmailRepository { get; }
        IClientesAcademiaRepository ClientesAcademiaRepository { get; }
        IClientesSistemaRepository ClientesSistemaRepository { get; }
        IAgendamentosRepository AgendamentosRepository { get; }
        IUsuariosTipoServicosRepository UsuariosTipoServicosRepository { get; }
        IProfilesRepository ProfilesRepository { get; }
        IEmpresasRepository EmpresasRepository { get; }
        IEstabelecimentosRepository EstabelecimentosRepository { get; }
        IEnderecoEstabelecimentoRepository EnderecoEstabelecimentoRepository { get; }
        IFuncionariosRepository FuncionariosRepository { get; }
        ICargosRepository CargosRepository { get; }
        IModalidadesRepository ModalidadesRepository { get; }
        IGradeHorarioItemRepository GradeHorarioItemRepository { get; }
        IGradeHorarioRepository GradeHorarioRepository { get; }
        ITurmaAulaRepository TurmaAulaRepository { get; }
        IReservaAulaRepository ReservaAulaRepository { get; }
        ICheckinRepository CheckinRepository { get; }
        IVisitantesRepository VisitantesRepository { get; }
        IVisitanteLinkPublicoRepository VisitanteLinkPublicoRepository { get; }
        IAuthMagicLinkRepository AuthMagicLinkRepository { get; }
        IPlanosAcademiaRepository PlanosAcademiaRepository { get; }
        IPlanoAlunoRepository PlanoAlunoRepository { get; }
        IContratoAlunoRepository ContratoAlunoRepository { get; }
        ICongelamentoContratoRepository CongelamentoContratoRepository { get; }
        IMensalidadeContratoRepository MensalidadeContratoRepository { get; }
        IPagamentoMensalidadeRepository PagamentoMensalidadeRepository { get; }
        IFeedInstitucionalRepository FeedInstitucionalRepository { get; }
        ITipoUsuarioContratoRepository TipoUsuarioContratoRepository { get; }
        ITipoUsuarioRepository TipoUsuarioRepository { get; }
        IPartnerIntegrationConfigRepository PartnerIntegrationConfigRepository { get; }
        IPartnerMemberMappingRepository PartnerMemberMappingRepository { get; }
        IPartnerClassMappingRepository PartnerClassMappingRepository { get; }
        IPartnerReservationMappingRepository PartnerReservationMappingRepository { get; }
        IPartnerCheckinMappingRepository PartnerCheckinMappingRepository { get; }
        IPartnerWebhookLogRepository PartnerWebhookLogRepository { get; }
        IPartnerOperationLogRepository PartnerOperationLogRepository { get; }
        IContaReceberRepository ContaReceberRepository { get; }
        IRecebimentoRepository RecebimentoRepository { get; }
        IMovimentoCaixaRepository MovimentoCaixaRepository { get; }
        IContaPagarRepository ContaPagarRepository { get; }
        IConfiguracaoFinanceiraEstabelecimentoRepository ConfiguracaoFinanceiraEstabelecimentoRepository { get; }
        Task Save();
        Task<IDbContextTransaction> BeginTransactionAsync();
        Task ExecuteInTransactionAsync(Func<Task> operation);
        Task<T> ExecuteInTransactionAsync<T>(Func<Task<T>> operation);
        Task<int> CommitAsync();
    }
}
