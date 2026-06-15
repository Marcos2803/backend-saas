using fourfit.Core.Auth.Contracts;
using fourfit.Core.Auth.Exceptions;
using fourfit.Core.Auth.Operational;
using fourfit.Core.TurmasAula.Contracts;
using fourfit.Domain.Auth.Session;
using fourfit.Domain.Entities;
using fourfit.Domain.Intefaces;

namespace fourfit.Core.TurmasAula.Services
{
    public sealed class AlunoSelfServiceContextService : IAlunoSelfServiceContextService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IOperationalContextService _operationalContextService;
        private readonly ICurrentSessionContextAccessor _currentSessionContextAccessor;

        public AlunoSelfServiceContextService(
            IUnitOfWork unitOfWork,
            IOperationalContextService operationalContextService,
            ICurrentSessionContextAccessor currentSessionContextAccessor)
        {
            _unitOfWork = unitOfWork;
            _operationalContextService = operationalContextService;
            _currentSessionContextAccessor = currentSessionContextAccessor;
        }

        public async Task<AlunoSelfServiceContextDto> ResolveAsync(
            string requiredScope,
            CancellationToken cancellationToken = default)
        {
            var currentSession = _currentSessionContextAccessor.GetCurrent();
            if (!currentSession.IsAuthenticated || string.IsNullOrWhiteSpace(currentSession.UserId))
            {
                throw new AuthException(
                    AuthErrorCodes.SessionInvalid,
                    "Sessao invalida ou expirada.");
            }

            var operationalContext = await _operationalContextService.RequireScopeAsync(
                requiredScope,
                cancellationToken: cancellationToken);

            var clienteAcademia = await _unitOfWork.ClientesAcademiaRepository.BuscarPorUsuarioOuEmailNoContextoAsync(
                currentSession.UserId,
                currentSession.Email,
                operationalContext.ActiveEmpresaId,
                operationalContext.ActiveEstabelecimentoId);

            if (clienteAcademia == null)
            {
                var candidatos = await _unitOfWork.ClientesAcademiaRepository.BuscarTodosPorUsuarioOuEmailAsync(
                    currentSession.UserId,
                    currentSession.Email);

                if (candidatos.Count > 0)
                {
                    throw new AuthException(
                        AuthErrorCodes.NoContext,
                        "O aluno autenticado nao possui cadastro no contexto ativo da sessao.");
                }

                throw new KeyNotFoundException("Cliente da academia nao encontrado para este usuario.");
            }

            EnsureClienteNoContextoAtivo(clienteAcademia, operationalContext);

            return new AlunoSelfServiceContextDto
            {
                Session = currentSession,
                OperationalContext = operationalContext,
                ClienteAcademia = clienteAcademia
            };
        }

        private static void EnsureClienteNoContextoAtivo(
            ClientesAcademia clienteAcademia,
            OperationalContextSnapshotDto operationalContext)
        {
            if (clienteAcademia.EmpresaId != operationalContext.ActiveEmpresaId ||
                clienteAcademia.EstabelecimentoId != operationalContext.ActiveEstabelecimentoId)
            {
                throw new AuthException(
                    AuthErrorCodes.NoContext,
                    "O aluno autenticado nao pertence a unidade ativa da sessao.");
            }
        }
    }
}
