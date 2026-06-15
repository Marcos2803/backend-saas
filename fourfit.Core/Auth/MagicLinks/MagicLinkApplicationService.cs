using System.Security.Cryptography;
using System.Text;
using fourfit.Core.Auth.Authentication;
using fourfit.Core.Auth.Contracts;
using fourfit.Core.Auth.Exceptions;
using fourfit.Core.Visitantes;
using fourfit.Domain.Constantes;
using fourfit.Domain.Entities;
using fourfit.Domain.Entities.Account;
using fourfit.Domain.Enumerables;
using fourfit.Domain.Intefaces;
using fourfit.Domain.Services;

namespace fourfit.Core.Auth.MagicLinks
{
    public sealed class MagicLinkApplicationService : IMagicLinkApplicationService
    {
        private static readonly TimeSpan LinkLifetime = TimeSpan.FromMinutes(15);

        private readonly IUnitOfWork _unitOfWork;
        private readonly IAuthenticationApplicationService _authenticationApplicationService;

        public MagicLinkApplicationService(
            IUnitOfWork unitOfWork,
            IAuthenticationApplicationService authenticationApplicationService)
        {
            _unitOfWork = unitOfWork;
            _authenticationApplicationService = authenticationApplicationService;
        }

        public async Task RequestAsync(
            RequestMagicLinkCommand command,
            string? ip,
            string? userAgent,
            CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(command);

            var email = command.Email?.Trim();
            if (string.IsNullOrWhiteSpace(email))
                throw new InvalidOperationException("E-mail e obrigatorio para enviar o link de acesso.");

            var purpose = ParsePurpose(command.Purpose);
            if (purpose == MagicLinkPurposeEnum.PasswordlessSignIn)
                throw new InvalidOperationException("Esta finalidade de link ainda nao esta habilitada neste fluxo.");

            var redirectPath = NormalizeRedirectPath(command.RedirectPath);
            var rawToken = GenerateToken();
            var tokenHash = ComputeHash(rawToken);
            var magicLinkUrl = BuildMagicLinkUrl(rawToken, redirectPath);
            Usuarios? usuario = null;
            Visitante? visitante = null;
            string nomeDestinatario = email;

            await _unitOfWork.ExecuteInTransactionAsync(async () =>
            {
                visitante = await ResolveVisitanteAsync(command.VisitanteId, email);
                usuario = await ResolveOrCreateUserAsync(email, visitante);

                if (usuario == null)
                    return;

                if (visitante != null)
                {
                    var normalizedEmail = VisitanteNormalization.NormalizeEmail(email);

                    if (string.IsNullOrWhiteSpace(visitante.Email) && !string.IsNullOrWhiteSpace(normalizedEmail))
                        visitante.AtualizarEmail(email, normalizedEmail);

                    if (!string.Equals(visitante.UserId, usuario.Id, StringComparison.OrdinalIgnoreCase))
                        visitante.DefinirUsuario(usuario.Id);

                    await _unitOfWork.VisitantesRepository.Atualizar(visitante);
                    await _unitOfWork.CommitAsync();
                }

                var linksAtivos = await _unitOfWork.AuthMagicLinkRepository.BuscarAtivosPorUsuarioAsync(
                    usuario.Id,
                    purpose);

                foreach (var linkAtivo in linksAtivos)
                {
                    linkAtivo.Revogar();
                    await _unitOfWork.AuthMagicLinkRepository.Atualizar(linkAtivo);
                }

                if (linksAtivos.Count > 0)
                    await _unitOfWork.CommitAsync();

                var novoLink = new AuthMagicLink();
                novoLink.Registrar(
                    usuario.Id,
                    visitante?.Id,
                    usuario.Email ?? email,
                    purpose,
                    tokenHash,
                    redirectPath,
                    DateTime.UtcNow.Add(LinkLifetime),
                    ip,
                    userAgent);

                await _unitOfWork.AuthMagicLinkRepository.Cadastrar(novoLink);
                nomeDestinatario = ResolveDisplayName(usuario, visitante, email);
            });

            if (usuario == null)
                return;

            var enviarEmail = new EnviarEmailAgendamentosServices(
                EmailServer.FROM_EMAIL,
                EmailServer.FROM_PASS);

            await enviarEmail.EnviarEmailMagicLinkAsync(
                nomeDestinatario,
                email,
                magicLinkUrl,
                DateTimeOffset.UtcNow.Add(LinkLifetime),
                _unitOfWork.LogErrorRepository);
        }

        public async Task<SignInResultDto> ConsumeAsync(
            ConsumeMagicLinkCommand command,
            string? ip,
            CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(command);

            if (string.IsNullOrWhiteSpace(command.Token))
                throw new AuthException(AuthErrorCodes.MagicLinkInvalid, "Link de acesso invalido.");

            var tokenHash = ComputeHash(command.Token.Trim());
            var link = await _unitOfWork.AuthMagicLinkRepository.BuscarPorTokenHashAsync(tokenHash);
            if (link == null)
                throw new AuthException(AuthErrorCodes.MagicLinkInvalid, "Link de acesso invalido.");

            if (link.RevokedAt.HasValue || link.ConsumedAt.HasValue)
                throw new AuthException(AuthErrorCodes.MagicLinkInvalid, "Este link de acesso nao esta mais disponivel.");

            if (link.ExpiresAt <= DateTime.UtcNow)
            {
                link.Revogar();
                await _unitOfWork.AuthMagicLinkRepository.Atualizar(link);
                await _unitOfWork.CommitAsync();
                throw new AuthException(AuthErrorCodes.MagicLinkExpired, "O link de acesso expirou. Solicite um novo envio.");
            }

            var usuario = await _unitOfWork.UsuariosRepository.FindUserById(link.UserId);
            if (usuario == null)
                throw new AuthException(AuthErrorCodes.MagicLinkInvalid, "Nao foi possivel validar o acesso solicitado.");

            if (!usuario.EmailConfirmed)
            {
                usuario.EmailConfirmed = true;
                var updateResult = await _unitOfWork.UsuariosRepository.UpdateUserAsync(usuario);
                if (!updateResult.Succeeded)
                {
                    throw new InvalidOperationException(
                        updateResult.Errors.FirstOrDefault()?.Description ??
                        "Nao foi possivel confirmar o e-mail do usuario.");
                }
            }

            var result = await _authenticationApplicationService.IssueSessionAsync(
                usuario.Id,
                command.IssueCookie,
                cancellationToken);

            link.Consumir(ip);
            await _unitOfWork.AuthMagicLinkRepository.Atualizar(link);
            await _unitOfWork.CommitAsync();

            return result;
        }

        private async Task<Visitante?> ResolveVisitanteAsync(long? visitanteId, string email)
        {
            if (!visitanteId.HasValue || visitanteId.Value <= 0)
                return null;

            var visitante = await _unitOfWork.VisitantesRepository.BuscarPorId(visitanteId.Value);
            if (visitante == null)
                return null;

            if (!string.IsNullOrWhiteSpace(visitante.Email) &&
                !string.Equals(visitante.Email.Trim(), email, StringComparison.OrdinalIgnoreCase))
            {
                return null;
            }

            return visitante;
        }

        private async Task<Usuarios?> ResolveOrCreateUserAsync(string email, Visitante? visitante)
        {
            var usuario = await _unitOfWork.UsuariosRepository.FindUserByEmailAsync(email);
            if (usuario != null)
            {
                var roles = await _unitOfWork.UsuariosRepository.GetRoles(usuario);
                var alreadyVisitor = roles.Contains("VISITANTE", StringComparer.OrdinalIgnoreCase);

                if (visitante == null && !alreadyVisitor)
                    return null;

                if (!alreadyVisitor)
                    await EnsureVisitorRoleAsync(usuario);

                return usuario;
            }

            if (visitante == null)
                return null;

            usuario = BuildVisitorUser(email, visitante);
            var createResult = await _unitOfWork.UsuariosRepository.CreateUserAsync(usuario);
            if (!createResult.Succeeded)
            {
                throw new InvalidOperationException(
                    createResult.Errors.FirstOrDefault()?.Description ??
                    "Nao foi possivel criar o usuario do visitante.");
            }

            var roleResult = await _unitOfWork.UsuariosRepository.AddToRoleAsync(usuario, "VISITANTE");
            if (!roleResult.Succeeded)
            {
                throw new InvalidOperationException(
                    roleResult.Errors.FirstOrDefault()?.Description ??
                    "Nao foi possivel atribuir o perfil VISITANTE ao usuario.");
            }

            return usuario;
        }

        private async Task EnsureVisitorRoleAsync(Usuarios usuario)
        {
            var roles = await _unitOfWork.UsuariosRepository.GetRoles(usuario);
            if (roles.Contains("VISITANTE", StringComparer.OrdinalIgnoreCase))
                return;

            var result = await _unitOfWork.UsuariosRepository.AddToRoleAsync(usuario, "VISITANTE");
            if (!result.Succeeded)
            {
                throw new InvalidOperationException(
                    result.Errors.FirstOrDefault()?.Description ??
                    "Nao foi possivel habilitar o acesso de visitante para o usuario.");
            }
        }

        private static Usuarios BuildVisitorUser(string email, Visitante visitante)
        {
            var (primeiroNome, ultimoNome) = SplitName(visitante.Nome);

            return new Usuarios
            {
                UserName = email,
                Email = email,
                PrimeiroNome = primeiroNome,
                UltimoNome = ultimoNome,
                PhoneNumber = string.IsNullOrWhiteSpace(visitante.Telefone) ? null : visitante.Telefone.Trim(),
                DataCadastro = DateTime.Now,
                TipoContaId = (int)TipoContaEnum.ALFA,
                EmpresaId = visitante.EmpresaId,
                EstabelecimentoId = visitante.EstabelecimentoId
            };
        }

        private static MagicLinkPurposeEnum ParsePurpose(string? purpose)
        {
            if (string.IsNullOrWhiteSpace(purpose))
                return MagicLinkPurposeEnum.VisitorAccess;

            return Enum.TryParse<MagicLinkPurposeEnum>(purpose.Trim(), true, out var parsed)
                ? parsed
                : throw new InvalidOperationException("Finalidade do link de acesso invalida.");
        }

        private static string NormalizeRedirectPath(string? redirectPath)
        {
            if (string.IsNullOrWhiteSpace(redirectPath))
                return "/AreaVisitante";

            var normalized = redirectPath.Trim();
            return normalized.StartsWith('/') ? normalized : $"/{normalized}";
        }

        private static string BuildMagicLinkUrl(string rawToken, string redirectPath)
        {
            var baseUrl = FrontendServer.PUBLIC_WEB_BASE_URL.TrimEnd('/');
            var encodedToken = Uri.EscapeDataString(rawToken);
            var encodedRedirect = Uri.EscapeDataString(redirectPath);
            return $"{baseUrl}/auth/magic?token={encodedToken}&redirect={encodedRedirect}";
        }

        private static string GenerateToken()
        {
            return Convert.ToBase64String(RandomNumberGenerator.GetBytes(32))
                .Replace("+", "-")
                .Replace("/", "_")
                .TrimEnd('=');
        }

        private static string ComputeHash(string value)
        {
            var bytes = SHA256.HashData(Encoding.UTF8.GetBytes(value));
            return Convert.ToHexString(bytes);
        }

        private static string ResolveDisplayName(Usuarios usuario, Visitante? visitante, string email)
        {
            var nomeUsuario = string.Join(" ", new[] { usuario.PrimeiroNome, usuario.UltimoNome }
                .Where(x => !string.IsNullOrWhiteSpace(x)))
                .Trim();

            if (!string.IsNullOrWhiteSpace(nomeUsuario))
                return nomeUsuario;

            if (!string.IsNullOrWhiteSpace(visitante?.Nome))
                return visitante.Nome.Trim();

            return email;
        }

        private static (string? primeiroNome, string? ultimoNome) SplitName(string? nomeCompleto)
        {
            if (string.IsNullOrWhiteSpace(nomeCompleto))
                return (null, null);

            var parts = nomeCompleto.Trim()
                .Split(' ', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

            if (parts.Length == 0)
                return (null, null);

            if (parts.Length == 1)
                return (parts[0], null);

            return (parts[0], string.Join(" ", parts.Skip(1)));
        }
    }
}
