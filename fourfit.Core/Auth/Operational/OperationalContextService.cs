using fourfit.Core.Auth.Contracts;
using fourfit.Core.Auth.Exceptions;
using fourfit.Core.Auth.Membership;
using fourfit.Domain.Auth.Session;

namespace fourfit.Core.Auth.Operational
{
    public sealed class OperationalContextService : IOperationalContextService
    {
        private readonly ICurrentSessionContextAccessor _currentSessionContextAccessor;
        private readonly IMembershipContextService _membershipContextService;

        public OperationalContextService(
            ICurrentSessionContextAccessor currentSessionContextAccessor,
            IMembershipContextService membershipContextService)
        {
            _currentSessionContextAccessor = currentSessionContextAccessor;
            _membershipContextService = membershipContextService;
        }

        public async Task<OperationalContextSnapshotDto> RequireActiveAsync(
            int? empresaId = null,
            int? estabelecimentoId = null,
            CancellationToken cancellationToken = default)
        {
            var session = _currentSessionContextAccessor.GetCurrent();

            if (!session.IsAuthenticated || string.IsNullOrWhiteSpace(session.UserId))
            {
                throw new AuthException(
                    AuthErrorCodes.SessionInvalid,
                    "Sessao invalida ou expirada.");
            }

            var membership = await _membershipContextService.BuildAsync(session.UserId, cancellationToken);

            if (!membership.OperationalAssignments.Any())
            {
                throw new AuthException(
                    AuthErrorCodes.NoMembership,
                    "Usuario autenticado sem vinculo operacional valido.");
            }

            var activeEstabelecimentoId = session.ActiveEstabelecimentoId
                ?? estabelecimentoId
                ?? membership.ActiveEstabelecimentoId;
            var activeEmpresaId = session.ActiveEmpresaId
                ?? empresaId
                ?? membership.ActiveEmpresaId;

            if (!activeEmpresaId.HasValue && activeEstabelecimentoId.HasValue)
            {
                activeEmpresaId = await _membershipContextService.BuscarEmpresaDoEstabelecimentoAsync(
                    activeEstabelecimentoId.Value,
                    cancellationToken);
            }

            if (!activeEmpresaId.HasValue || !activeEstabelecimentoId.HasValue)
            {
                throw new AuthException(
                    AuthErrorCodes.NoContext,
                    "Nenhuma unidade ativa foi definida para a sessao atual.");
            }

            if (!membership.EmpresaIds.Contains(activeEmpresaId.Value) ||
                !membership.EstabelecimentoIds.Contains(activeEstabelecimentoId.Value))
            {
                throw new AuthException(
                    AuthErrorCodes.NoContext,
                    "O contexto ativo da sessao nao e mais valido para este usuario.");
            }

            var activeAssignment = membership.OperationalAssignments.FirstOrDefault(assignment =>
                assignment.EmpresaId == activeEmpresaId.Value &&
                assignment.EstabelecimentoId == activeEstabelecimentoId.Value);

            if (activeAssignment == null)
            {
                if (membership.OperationalAssignments.Any(assignment => assignment.CargoId.HasValue))
                {
                    throw new AuthException(
                        AuthErrorCodes.NoContext,
                        "Usuario possui cargo operacional em outra unidade. Altere a unidade ativa para continuar.");
                }

                throw new AuthException(
                    AuthErrorCodes.NoMembership,
                    "Usuario autenticado sem contexto operacional valido na unidade ativa.");
            }

            var hasOperationalScopes = activeAssignment.Scopes.Any(scope =>
                !string.IsNullOrWhiteSpace(scope));

            if (!activeAssignment.CargoId.HasValue && !hasOperationalScopes)
            {
                throw new AuthException(
                    AuthErrorCodes.NoMembership,
                    "Usuario autenticado sem cargo operacional valido na unidade ativa.");
            }

            if (empresaId.HasValue && empresaId.Value > 0 && empresaId.Value != activeEmpresaId.Value)
            {
                throw new AuthException(
                    AuthErrorCodes.NoContext,
                    "A empresa informada nao corresponde a empresa ativa da sessao.");
            }

            if (estabelecimentoId.HasValue &&
                estabelecimentoId.Value > 0 &&
                estabelecimentoId.Value != activeEstabelecimentoId.Value)
            {
                throw new AuthException(
                    AuthErrorCodes.NoContext,
                    "O estabelecimento informado nao corresponde a unidade ativa da sessao.");
            }

            return new OperationalContextSnapshotDto
            {
                Session = session,
                Membership = membership,
                ActiveAssignment = activeAssignment,
                ActiveEmpresaId = activeEmpresaId.Value,
                ActiveEstabelecimentoId = activeEstabelecimentoId.Value,
                ActiveProfile = session.ActiveProfile ?? membership.ActiveProfile,
                ActiveCargoId = activeAssignment.CargoId,
                ActiveCargoNome = activeAssignment.CargoNome,
                Scopes = activeAssignment.Scopes
            };
        }

        public async Task<OperationalContextSnapshotDto> RequireScopeAsync(
            string requiredScope,
            int? empresaId = null,
            int? estabelecimentoId = null,
            CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrWhiteSpace(requiredScope))
                throw new ArgumentException("O scope requerido e obrigatorio.", nameof(requiredScope));

            var context = await RequireActiveAsync(empresaId, estabelecimentoId, cancellationToken);

            if (!context.Scopes.Any(scope => ScopeMatches(scope, requiredScope)))
            {
                throw new AuthException(
                    AuthErrorCodes.ScopeForbidden,
                    $"O usuario autenticado nao possui o scope requerido: {requiredScope}.");
            }

            return context;
        }

        private static bool ScopeMatches(string currentScope, string requiredScope)
        {
            if (string.Equals(currentScope, requiredScope, StringComparison.OrdinalIgnoreCase))
                return true;

            return (NormalizeScope(currentScope), NormalizeScope(requiredScope)) switch
            {
                ("unit.staff.read", "unit.funcionarios.read") => true,
                ("unit.funcionarios.read", "unit.staff.read") => true,
                ("unit.staff.write", "unit.funcionarios.write") => true,
                ("unit.funcionarios.write", "unit.staff.write") => true,
                _ => false
            };
        }

        private static string NormalizeScope(string scope)
        {
            return string.IsNullOrWhiteSpace(scope)
                ? string.Empty
                : scope.Trim().ToLowerInvariant();
        }
    }
}
