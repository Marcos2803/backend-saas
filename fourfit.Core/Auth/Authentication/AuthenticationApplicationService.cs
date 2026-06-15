using System.Text.Json;
using fourfit.Core.Auth.Contracts;
using fourfit.Core.Auth.Exceptions;
using fourfit.Core.Auth.Membership;
using fourfit.Core.Auth.Session;
using fourfit.Domain.Entities.Account;
using fourfit.Domain.Intefaces;
using fourfit.Domain.Jwt;

namespace fourfit.Core.Auth.Authentication
{
    public sealed class AuthenticationApplicationService : IAuthenticationApplicationService
    {
        private static readonly TimeSpan TokenLifetime = TimeSpan.FromHours(1);

        private readonly IUsuariosRepository _usuariosRepository;
        private readonly IMembershipContextService _membershipContextService;
        private readonly IGenerateJwtTokenrRepository _generateJwtTokenrRepository;
        private readonly ICanonicalSessionBuilder _canonicalSessionBuilder;

        public AuthenticationApplicationService(
            IUsuariosRepository usuariosRepository,
            IMembershipContextService membershipContextService,
            IGenerateJwtTokenrRepository generateJwtTokenrRepository,
            ICanonicalSessionBuilder canonicalSessionBuilder)
        {
            _usuariosRepository = usuariosRepository;
            _membershipContextService = membershipContextService;
            _generateJwtTokenrRepository = generateJwtTokenrRepository;
            _canonicalSessionBuilder = canonicalSessionBuilder;
        }

        public async Task<SignInResultDto> SignInAsync(
            SignInCommand command,
            CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrWhiteSpace(command.UserName) || string.IsNullOrWhiteSpace(command.Password))
                throw new AuthException(AuthErrorCodes.InvalidCredentials, "Credenciais invalidas.");

            var user = await _usuariosRepository.FindUserByEmailAsync(command.UserName);
            if (user == null)
                throw new AuthException(AuthErrorCodes.InvalidCredentials, "Credenciais invalidas.");

            if (!await _usuariosRepository.IsEmailConfirmedAsync(user))
                throw new AuthException(AuthErrorCodes.InvalidCredentials, "Credenciais invalidas.");

            var passwordValida = await _usuariosRepository.CheckPasswordAsync(user, command.Password);
            if (!passwordValida)
                throw new AuthException(AuthErrorCodes.InvalidCredentials, "Credenciais invalidas.");

            return await IssueSessionAsync(user.Id, command.IssueCookie, cancellationToken);
        }

        public async Task<string> GenerateTokenAsync(
            SignInCommand command,
            CancellationToken cancellationToken = default)
        {
            var result = await SignInAsync(new SignInCommand
            {
                UserName = command.UserName,
                Password = command.Password,
                IssueCookie = false
            }, cancellationToken);

            return result.Token;
        }

        public async Task<SignInResultDto> SetActiveContextAsync(
            string userId,
            SetActiveContextCommand command,
            CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrWhiteSpace(userId))
                throw new AuthException(AuthErrorCodes.SessionInvalid, "Sessao invalida ou expirada.");

            ArgumentNullException.ThrowIfNull(command);

            var user = await _usuariosRepository.FindUserById(userId);
            if (user == null)
                throw new AuthException(AuthErrorCodes.SessionInvalid, "Sessao invalida ou expirada.");

            var membership = await _membershipContextService.BuildAsync(userId, cancellationToken);
            var resolvedMembership = await ResolveActiveContextAsync(membership, command, cancellationToken);

            return await BuildSessionResultAsync(user, resolvedMembership, issueCookie: true, cancellationToken);
        }

        public async Task<SignInResultDto> IssueSessionAsync(
            string userId,
            bool issueCookie,
            CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrWhiteSpace(userId))
                throw new AuthException(AuthErrorCodes.SessionInvalid, "Sessao invalida ou expirada.");

            var user = await _usuariosRepository.FindUserById(userId);
            if (user == null)
                throw new AuthException(AuthErrorCodes.SessionInvalid, "Sessao invalida ou expirada.");

            var membership = await _membershipContextService.BuildAsync(user.Id, cancellationToken);
            var hasMembership = membership.Roles.Any()
                || membership.EmpresaIds.Any()
                || membership.EstabelecimentoIds.Any();

            if (!hasMembership)
                throw new AuthException(AuthErrorCodes.NoMembership, "Usuario sem vinculo valido.");

            return await BuildSessionResultAsync(user, membership, issueCookie, cancellationToken);
        }

        private async Task<MembershipSnapshotDto> ResolveActiveContextAsync(
            MembershipSnapshotDto membership,
            SetActiveContextCommand command,
            CancellationToken cancellationToken)
        {
            var requestedEmpresaId = command.ActiveEmpresaId ?? membership.ActiveEmpresaId;
            var requestedEstabelecimentoId = command.ActiveEstabelecimentoId ?? membership.ActiveEstabelecimentoId;
            var requestedProfile = string.IsNullOrWhiteSpace(command.ActiveProfile)
                ? membership.ActiveProfile
                : command.ActiveProfile.Trim();

            if (requestedEmpresaId.HasValue && !membership.EmpresaIds.Contains(requestedEmpresaId.Value))
                throw new AuthException(AuthErrorCodes.NoContext, "Empresa ativa invalida para este usuario.");

            if (requestedEstabelecimentoId.HasValue && !membership.EstabelecimentoIds.Contains(requestedEstabelecimentoId.Value))
                throw new AuthException(AuthErrorCodes.NoContext, "Estabelecimento ativo invalido para este usuario.");

            if (!string.IsNullOrWhiteSpace(requestedProfile) &&
                !membership.Roles.Any(role => string.Equals(role, requestedProfile, StringComparison.OrdinalIgnoreCase)))
            {
                throw new AuthException(AuthErrorCodes.NoContext, "Perfil ativo invalido para este usuario.");
            }

            if (requestedEstabelecimentoId.HasValue)
            {
                var estabelecimento = await _membershipContextService.BuscarEmpresaDoEstabelecimentoAsync(
                    requestedEstabelecimentoId.Value,
                    cancellationToken);

                if (estabelecimento == null)
                    throw new AuthException(AuthErrorCodes.NoContext, "Estabelecimento ativo invalido para este usuario.");

                if (requestedEmpresaId.HasValue && requestedEmpresaId.Value != estabelecimento.Value)
                    throw new AuthException(AuthErrorCodes.NoContext, "A unidade ativa nao pertence a empresa ativa informada.");

                requestedEmpresaId = estabelecimento.Value;
            }

            var activeAssignment = requestedEstabelecimentoId.HasValue
                ? membership.OperationalAssignments.FirstOrDefault(a => a.EstabelecimentoId == requestedEstabelecimentoId.Value)
                : null;

            return new MembershipSnapshotDto
            {
                UserId = membership.UserId,
                Email = membership.Email,
                UserName = membership.UserName,
                FullName = membership.FullName,
                Roles = membership.Roles,
                EmpresaIds = membership.EmpresaIds,
                EstabelecimentoIds = membership.EstabelecimentoIds,
                ActiveEmpresaId = requestedEmpresaId,
                ActiveEstabelecimentoId = requestedEstabelecimentoId,
                ActiveProfile = requestedProfile,
                ActiveCargoId = activeAssignment?.CargoId,
                ActiveCargoNome = activeAssignment?.CargoNome,
                Scopes = activeAssignment?.Scopes ?? membership.Scopes,
                OperationalAssignments = membership.OperationalAssignments
            };
        }

        private async Task<SignInResultDto> BuildSessionResultAsync(
            Usuarios user,
            MembershipSnapshotDto membership,
            bool issueCookie,
            CancellationToken cancellationToken)
        {
            var userClaims = await _usuariosRepository.GetClaimsAsync(user) ?? Array.Empty<System.Security.Claims.Claim>();

            var token = await _generateJwtTokenrRepository.CreateTokenAsync(
                user,
                userClaims,
                membership.Roles,
                membership.EmpresaIds,
                membership.EstabelecimentoIds,
                membership.ActiveEmpresaId,
                membership.ActiveEstabelecimentoId,
                membership.ActiveProfile,
                membership.ActiveCargoId,
                membership.ActiveCargoNome,
                membership.Scopes,
                JsonSerializer.Serialize(membership.OperationalAssignments),
                cancellationToken);

            return new SignInResultDto
            {
                Token = token,
                Response = _canonicalSessionBuilder.BuildFromMembership(membership),
                ExpiresAtUtc = DateTime.UtcNow.Add(TokenLifetime),
                ShouldIssueCookie = issueCookie
            };
        }
    }
}
