using fourfit.Core.Auth.Contracts;
using fourfit.Domain.Auth.Session;

namespace fourfit.Core.Auth.Session
{
    public sealed class CanonicalSessionBuilder : ICanonicalSessionBuilder
    {
        public CanonicalSessionEnvelopeDto BuildFromMembership(MembershipSnapshotDto membership)
        {
            ArgumentNullException.ThrowIfNull(membership);

            return new CanonicalSessionEnvelopeDto
            {
                IsAuthenticated = true,
                Session = new SessionResponseDto
                {
                    UserId = membership.UserId,
                    Email = membership.Email,
                    UserName = membership.UserName,
                    FullName = membership.FullName,
                    Roles = membership.Roles,
                    EmpresaIds = ToStringIds(membership.EmpresaIds),
                    EstabelecimentoIds = ToStringIds(membership.EstabelecimentoIds),
                    ActiveEmpresaId = membership.ActiveEmpresaId?.ToString(),
                    ActiveEstabelecimentoId = membership.ActiveEstabelecimentoId?.ToString(),
                    ActiveProfile = membership.ActiveProfile,
                    ActiveCargoId = membership.ActiveCargoId?.ToString(),
                    ActiveCargoNome = membership.ActiveCargoNome,
                    Scopes = membership.Scopes,
                    OperationalAssignments = membership.OperationalAssignments
                }
            };
        }

        public CanonicalSessionEnvelopeDto BuildFromCurrentSession(CurrentSessionContext currentSession)
        {
            ArgumentNullException.ThrowIfNull(currentSession);

            return new CanonicalSessionEnvelopeDto
            {
                IsAuthenticated = currentSession.IsAuthenticated,
                Session = new SessionResponseDto
                {
                    UserId = currentSession.UserId ?? string.Empty,
                    Email = currentSession.Email,
                    UserName = currentSession.UserName,
                    FullName = currentSession.FullName,
                    Roles = currentSession.Roles,
                    EmpresaIds = ToStringIds(currentSession.EmpresaIds),
                    EstabelecimentoIds = ToStringIds(currentSession.EstabelecimentoIds),
                    ActiveEmpresaId = currentSession.ActiveEmpresaId?.ToString(),
                    ActiveEstabelecimentoId = currentSession.ActiveEstabelecimentoId?.ToString(),
                    ActiveProfile = currentSession.ActiveProfile,
                    ActiveCargoId = currentSession.ActiveCargoId?.ToString(),
                    ActiveCargoNome = currentSession.ActiveCargoNome,
                    Scopes = currentSession.Scopes,
                    OperationalAssignments = currentSession.OperationalAssignments
                        .Select(assignment => new OperationalAssignmentDto
                        {
                            EmpresaId = assignment.EmpresaId,
                            EstabelecimentoId = assignment.EstabelecimentoId,
                            CargoId = assignment.CargoId,
                            CargoNome = assignment.CargoNome,
                            Scopes = assignment.Scopes,
                            Source = assignment.Source
                        })
                        .ToArray()
                }
            };
        }

        private static IReadOnlyCollection<string> ToStringIds(IEnumerable<int> ids)
        {
            return ids?
                .Distinct()
                .Select(id => id.ToString())
                .ToArray() ?? Array.Empty<string>();
        }
    }
}
