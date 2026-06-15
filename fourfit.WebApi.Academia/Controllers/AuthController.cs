using System.Net;
using AutoMapper;
using fourfit.Core.Auth.Authentication;
using fourfit.Core.Auth.Contracts;
using fourfit.Core.Auth.Exceptions;
using fourfit.Core.Auth.MagicLinks;
using fourfit.Core.Auth.Membership;
using fourfit.Core.Auth.Session;
using fourfit.Domain.Auth.Session;
using fourfit.Domain.Constantes;
using fourfit.Domain.Entities.Account;
using fourfit.Domain.Enumerables;
using fourfit.Domain.Intefaces;
using fourfit.Domain.Messages;
using fourfit.Domain.MessagesErros;
using fourfit.Domain.Services;
using fourfit.WebApi.Academia.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace fourfit.WebApi.Academia.Controllers
{
    [Route("api/v1/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly ILogsErrorRepository _logsErrorRepository;
        private readonly IWebHostEnvironment _webHostEnvironment;
        private readonly ICurrentSessionContextAccessor _currentSessionContextAccessor;
        private readonly IAuthenticationApplicationService _authenticationApplicationService;
        private readonly IMagicLinkApplicationService _magicLinkApplicationService;
        private readonly ICanonicalSessionBuilder _canonicalSessionBuilder;
        private readonly IMembershipContextService _membershipContextService;

        public AuthController(
            IUnitOfWork unitOfWork,
            IMapper mapper,
            IHttpContextAccessor httpContextAccessor,
            ILogsErrorRepository logsErrorRepository,
            IWebHostEnvironment webHostEnvironment,
            ICurrentSessionContextAccessor currentSessionContextAccessor,
            IAuthenticationApplicationService authenticationApplicationService,
            IMagicLinkApplicationService magicLinkApplicationService,
            ICanonicalSessionBuilder canonicalSessionBuilder,
            IMembershipContextService membershipContextService)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _httpContextAccessor = httpContextAccessor;
            _logsErrorRepository = logsErrorRepository;
            _webHostEnvironment = webHostEnvironment;
            _currentSessionContextAccessor = currentSessionContextAccessor;
            _authenticationApplicationService = authenticationApplicationService;
            _magicLinkApplicationService = magicLinkApplicationService;
            _canonicalSessionBuilder = canonicalSessionBuilder;
            _membershipContextService = membershipContextService;
        }

        [AllowAnonymous]
        [HttpPost("SignUp")]
        public async Task<IActionResult> SignUp(UsuariosSignUpViewModels models)
        {
            try
            {
                var mapper = _mapper.Map<Usuarios>(models);
                var ExistUser = await _unitOfWork.UsuariosRepository.FindUserByEmailAsync(models.Email);
                if (ExistUser == null)
                {
                    const string roleCadastro = "ADMINISTRADOR_EMPRESA";

                    mapper.DataCadastro = DateTime.Now;
                    mapper.TipoContaId = (int)TipoContaEnum.ALFA;
                    mapper.PasswordHash = models.Senha;
                    mapper.UserName = models.Email;

                    if (models.Senha != models.ConfirmeSenha)
                    {
                        return BadRequest(new { message = ErrorMessages.CustomMessage("As senhas nÃ£o conferem") });
                    }

                    var result = await _unitOfWork.UsuariosRepository.CreateUserAsync(mapper, models.Senha);
                    if (result.Succeeded)
                    {
                        var rolesDisponiveis = await _unitOfWork.UserManagerRepository.GetAllRoles();
                        var roleCadastroExiste = rolesDisponiveis?.Any(role =>
                            string.Equals(role.Name, roleCadastro, StringComparison.OrdinalIgnoreCase)) == true;

                        if (!roleCadastroExiste)
                        {
                            await _unitOfWork.UsuariosRepository.DeleteUserAsync(mapper);
                        return BadRequest(new
                        {
                            message = ErrorMessages.CustomMessage(
                                    $"A role {roleCadastro} nao esta cadastrada no sistema.")
                        });
                        }

                        var resultRole = await _unitOfWork.UsuariosRepository.AddToRoleAsync(mapper, roleCadastro);
                        if (!resultRole.Succeeded)
                        {
                            await _unitOfWork.UsuariosRepository.DeleteUserAsync(mapper);

                            var descricaoErroRole = resultRole.Errors.FirstOrDefault()?.Description
                                ?? $"Nao foi possivel atribuir a role {roleCadastro} ao usuario.";

                            return BadRequest(new
                            {
                                message = ErrorMessages.CustomMessage(descricaoErroRole)
                            });
                        }

                        try
                        {
                            await _unitOfWork.UsuariosRepository.GenerateEmailConfirmationTokenAsync(mapper);
                            var enviarEmail = new EnviarEmailAgendamentosServices(
                                             fromEmail: EmailServer.FROM_EMAIL,
                                             fromPassword: EmailServer.FROM_PASS
                                         );

                            await enviarEmail.EnviarEmailAsync(
                                 nomeCompleto: $"{models.PrimeiroNome} {models.UltimoNome}",
                                 destinatario: models.Email,
                                 assunto: "Four Fit gestao de academias",
                                 mensagem: "Conta criada com sucesso!",
                                 _logsErrorRepository
                                 );
                        }
                        catch (Exception exEmail)
                        {
                            var httpContext = _httpContextAccessor.HttpContext;
                            await ErrorLoggerService.LogErrorAsync(
                                _unitOfWork,
                                "SignUp / EnvioEmail",
                                exEmail.Message,
                                mapper.Id,
                                httpContext
                            );
                        }

                        return Ok(new
                        {
                            success = true,
                            message = $"Conta criada com sucesso, {models.PrimeiroNome}!",
                            data = new
                            {
                                userId = mapper.Id
                            }
                        });
                    }
                    else
                    {
                        foreach (var erro in result.Errors)
                        {
                            return BadRequest(new { message = ErrorMessages.CustomMessage(erro.Description) });
                        }
                    }
                }
                else
                {
                    var httpContext = _httpContextAccessor.HttpContext;
                    await ErrorLoggerService.LogErrorAsync(
                        _unitOfWork,
                        "SignUp",
                        "Usuario ja existe",
                        ExistUser.Id,
                        httpContext
                        );
                    return BadRequest(new { message = ErrorMessages.CustomMessage("Usuario ja existe") });
                }
            }
            catch (Exception ex)
            {
                var httpContext = _httpContextAccessor.HttpContext;
                await ErrorLoggerService.LogErrorAsync(
                    _unitOfWork,
                    "SignUp",
                    ex.Message,
                    null,
                    httpContext
                    );
            }
            return BadRequest(new { message = $"Ocorreu um erro interno. Tente novamente mais tarde." });
        }

        [HttpPost("SignIn")]
        [AllowAnonymous]
        public async Task<IActionResult> SignIn([FromBody] UsuariosSignInViewModel model, CancellationToken cancellationToken)
        {
            try
            {
                if (!ModelState.IsValid)
                    return Unauthorized(AuthError(AuthErrorCodes.InvalidCredentials, "Credenciais inválidas."));

                var result = await _authenticationApplicationService.SignInAsync(
                    new SignInCommand
                    {
                        UserName = model.UserName,
                        Password = model.Password,
                        IssueCookie = true
                    },
                    cancellationToken);

                if (result.ShouldIssueCookie)
                {
                    Response.Cookies.Append("authToken", result.Token, BuildAuthCookieOptions(result.ExpiresAtUtc));
                }

                return Ok(new
                {
                    token = result.Token,
                    isAuthenticated = result.Response.IsAuthenticated,
                    session = result.Response.Session
                });
            }
            catch (AuthException ex)
            {
                return AuthErrorResult(ex);
            }
            catch (Exception ex)
            {
                var httpContext = _httpContextAccessor.HttpContext;
                await ErrorLoggerService.LogErrorAsync(
                    _unitOfWork,
                    "SignIn",
                    ex.Message,
                    null,
                    httpContext
                    );
                return StatusCode(500, new { message = "Ocorreu um erro interno ao tentar realizar o login." });
            }
        }

        [HttpPost("ChangePassWord")]
        public async Task<IActionResult> ChangePassword(ChangePasswordViewModel model)
        {
            try
            {
                var result = await _unitOfWork.UsuariosRepository.FindUserByNameAsync(model.Email);
                if (result != null)
                {
                    var map = _mapper.Map<Usuarios>(model);
                    await _unitOfWork.UsuariosRepository.ChangePasswordAsync(result, model.OldPassword, model.NewPassword);
                    return Ok(SuccessMessage.Success);
                }
                else
                {
                    return BadRequest(ErrorMessages.NotFound);
                }
            }
            catch (Exception ex)
            {
                var httpContext = _httpContextAccessor.HttpContext;
                await ErrorLoggerService.LogErrorAsync(
                    _unitOfWork,
                    "AuthController / ChangePassword",
                    ex.Message,
                    model.Email,
                    httpContext
                    );
            }
            return BadRequest();
        }

        [HttpPost("ForgotPassword")]
        public async Task<IActionResult> ForgotPassword(ForgotPasswordViewModel model)
        {
            try
            {
                var user = await _unitOfWork.UsuariosRepository.FindUserByEmailAsync(model.Email);
                if (user != null)
                {
                    var token = await _unitOfWork.UsuariosRepository.ForgotPassword(user);
                    var enviarEmail = new EnviarEmailAgendamentosServices(
                        fromEmail: EmailServer.FROM_EMAIL,
                        fromPassword: EmailServer.FROM_PASS
                    );
                    var nomeCompleto = $"{user.PrimeiroNome} {user.UltimoNome}".Trim();

                    await enviarEmail.EnviarEmailRecuperacaoSenhaAsync(
                        string.IsNullOrWhiteSpace(nomeCompleto) ? user.UserName ?? model.Email : nomeCompleto,
                        model.Email,
                        token,
                        _logsErrorRepository
                    );
                }

                return Ok(new { success = true, message = "Se o e-mail estiver cadastrado, enviaremos as instrucoes de recuperacao." });
            }
            catch (Exception ex)
            {
                var httpContext = _httpContextAccessor.HttpContext;
                await ErrorLoggerService.LogErrorAsync(
                    _unitOfWork,
                    "AuthController / ForgotPassword",
                    ex.Message,
                    model.Email,
                    httpContext
                    );
            }
            return BadRequest();
        }

        [HttpGet("GetRoles")]
        [CustomAuthorizationFilterAttribute("Admin")]
        public async Task<IActionResult> GetRolesUser(string Id)
        {
            try
            {
                var result = await _unitOfWork.UsuariosRepository.GetRoles(new Usuarios
                {
                    Id = Id
                });
                return Ok(result);
            }
            catch (Exception ex)
            {
                var httpContext = _httpContextAccessor.HttpContext;
                await ErrorLoggerService.LogErrorAsync(
                    _unitOfWork,
                    "AuthController / GetRolesUser",
                    ex.Message,
                    Id,
                    httpContext
                    );
            }
            return BadRequest();
        }

        [HttpGet("GetUserById")]
        [CustomAuthorizationFilterAttribute("Admin")]
        public async Task<IActionResult> GetUserById(string Id)
        {
            try
            {
                var result = await _unitOfWork.UsuariosRepository.FindUserById(Id);
                return Ok(result);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        [HttpPost("ResetPassword")]
        public async Task<IActionResult> ResetPassword(ResetPasswordViewModel model)
        {
            try
            {
                var user = await _unitOfWork.UsuariosRepository.FindUserByEmailAsync(model.Email);
                if (user != null)
                {
                    var result = await _unitOfWork.UsuariosRepository.ResetPasswordAsync(user, model.Token, model.Password);
                    if (!result.Succeeded)
                    {
                        foreach (var erro in result.Errors)
                        {
                            ModelState.AddModelError("", erro.Description);
                        }
                    }
                    return Ok(ErrorMessages.CustomMessage("Senha alterada com sucesso!"));
                }
                else
                {
                    return BadRequest(ErrorMessages.NotFound);
                }
            }
            catch (Exception ex)
            {
                var httpContext = _httpContextAccessor.HttpContext;
                await ErrorLoggerService.LogErrorAsync(
                    _unitOfWork,
                    "AuthController / ResetPassword",
                    ex.Message,
                    model.Email,
                    httpContext
                    );
                throw;
            }
        }

        [HttpPost("ConfirmarEmail")]
        public async Task<IActionResult> ConfirmarEmail(ConfirmEmailViewModel model)
        {
            try
            {
                if (model.Email == null)
                {
                    return BadRequest("Token ou ID de usuÃ¡rio invÃ¡lido.");
                }
                var email = await _unitOfWork.UsuariosRepository.FindUserByEmailAsync(model.Email);
                if (email == null)
                {
                    return BadRequest("UsuÃ¡rio nÃ£o encontrado.");
                }
                email.EmailConfirmed = true;
                var token = await _unitOfWork.UsuariosRepository.GenerateEmailConfirmationTokenAsync(email);
                var result = await _unitOfWork.UsuariosRepository.ConfirmEmailAsync(email, token);
                if (result.Succeeded)
                {
                    return Ok("E-mail confirmado com sucesso!");
                }

                return BadRequest("Falha ao confirmar o e-mail.");
            }
            catch (Exception ex)
            {
                var httpContext = _httpContextAccessor.HttpContext;
                await ErrorLoggerService.LogErrorAsync(
                    _unitOfWork,
                    "AuthController / ConfirmarEmail",
                    ex.Message,
                    model.Email,
                    httpContext
                    );
                return StatusCode((int)HttpStatusCode.InternalServerError, ex.Message);
            }
        }

        [HttpGet("GetUsuerAll")]
        [CustomAuthorizationFilterAttribute("Admin")]
        public async Task<IActionResult> GetUsuerAll(int status)
        {
            try
            {
                IEnumerable<Usuarios> result;
                if (status == 0)
                {
                    result = await _unitOfWork.UsuariosTipoServicosRepository.BuscarUsuarios();
                }
                else
                {
                    result = await _unitOfWork.UsuariosTipoServicosRepository.BuscarUsuariosPorStatus(status);
                }

                if (result != null && result.Any())
                {
                    return Ok(result.Select(u => new
                    {
                        u.Id,
                        u.UserName,
                        u.PrimeiroNome,
                        u.UltimoNome,
                        u.Email,
                        u.DataCadastro,
                        u.EmailConfirmed,
                        u.GenerosId,
                        TipoConta = new
                        {
                            u.TipoConta?.Id,
                            u.TipoConta?.Tipo,
                        },
                        Generos = new
                        {
                            u.Generos?.Id,
                            u.Generos?.Name
                        }
                    }));
                }
                else
                {
                    NoContent();
                }
                return BadRequest("Houve um erro");
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Erro ao buscar usuÃ¡rios: {ex.Message}");
            }
        }

        [AllowAnonymous]
        [HttpGet("whoami")]
        public IActionResult WhoAmI()
        {
            var currentSession = _currentSessionContextAccessor.GetCurrent();
            if (!currentSession.IsAuthenticated)
                return Unauthorized(AuthError(AuthErrorCodes.SessionInvalid, "Sessão inválida ou expirada."));

            if (string.IsNullOrWhiteSpace(currentSession.UserId))
                return Unauthorized(AuthError(AuthErrorCodes.SessionInvalid, "Sessão inválida ou expirada."));

            try
            {
                var membership = _membershipContextService
                    .BuildAsync(
                        currentSession.UserId,
                        new MembershipContextPreferenceDto
                        {
                            ActiveEmpresaId = currentSession.ActiveEmpresaId,
                            ActiveEstabelecimentoId = currentSession.ActiveEstabelecimentoId,
                            ActiveProfile = currentSession.ActiveProfile
                        },
                        HttpContext.RequestAborted)
                    .GetAwaiter()
                    .GetResult();

                return Ok(_canonicalSessionBuilder.BuildFromMembership(membership));
            }
            catch
            {
                return Ok(_canonicalSessionBuilder.BuildFromCurrentSession(currentSession));
            }
        }

        [HttpPost("Token")]
        [AllowAnonymous]
        public async Task<IActionResult> Token([FromBody] UsuariosSignInViewModel model, CancellationToken cancellationToken)
        {
            try
            {
                if (!ModelState.IsValid)
                    return Unauthorized(AuthError(AuthErrorCodes.InvalidCredentials, "Credenciais inválidas."));

                var result = await _authenticationApplicationService.SignInAsync(
                    new SignInCommand
                    {
                        UserName = model.UserName,
                        Password = model.Password,
                        IssueCookie = false
                    },
                    cancellationToken);

                return Ok(new
                {
                    token = result.Token,
                    isAuthenticated = result.Response.IsAuthenticated,
                    session = result.Response.Session
                });
            }
            catch (AuthException ex)
            {
                return AuthErrorResult(ex);
            }
            catch (Exception ex)
            {
                var httpContext = _httpContextAccessor.HttpContext;
                await ErrorLoggerService.LogErrorAsync(
                    _unitOfWork,
                    "Token",
                    ex.Message,
                    null,
                    httpContext
                    );
                return StatusCode(500, new { message = "Ocorreu um erro interno ao tentar gerar o token." });
            }
        }

        [AllowAnonymous]
        [HttpPost("MagicLink/Request")]
        public async Task<IActionResult> RequestMagicLink(
            [FromBody] RequestMagicLinkCommand command,
            CancellationToken cancellationToken)
        {
            try
            {
                await _magicLinkApplicationService.RequestAsync(
                    command,
                    HttpContext.Connection.RemoteIpAddress?.ToString(),
                    Request.Headers.UserAgent.ToString(),
                    cancellationToken);

                return Ok(new
                {
                    success = true,
                    message = "Se o e-mail estiver habilitado, enviaremos um link de acesso."
                });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                var httpContext = _httpContextAccessor.HttpContext;
                await ErrorLoggerService.LogErrorAsync(
                    _unitOfWork,
                    "RequestMagicLink",
                    ex.Message,
                    null,
                    httpContext
                );
                return StatusCode(500, new { message = "Ocorreu um erro interno ao solicitar o link de acesso." });
            }
        }

        [AllowAnonymous]
        [HttpPost("MagicLink/Consume")]
        public async Task<IActionResult> ConsumeMagicLink(
            [FromBody] ConsumeMagicLinkCommand command,
            CancellationToken cancellationToken)
        {
            try
            {
                var result = await _magicLinkApplicationService.ConsumeAsync(
                    command,
                    HttpContext.Connection.RemoteIpAddress?.ToString(),
                    cancellationToken);

                if (result.ShouldIssueCookie)
                {
                    Response.Cookies.Append("authToken", result.Token, BuildAuthCookieOptions(result.ExpiresAtUtc));
                }

                return Ok(new
                {
                    token = result.Token,
                    isAuthenticated = result.Response.IsAuthenticated,
                    session = result.Response.Session
                });
            }
            catch (AuthException ex)
            {
                return AuthErrorResult(ex);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                var httpContext = _httpContextAccessor.HttpContext;
                await ErrorLoggerService.LogErrorAsync(
                    _unitOfWork,
                    "ConsumeMagicLink",
                    ex.Message,
                    null,
                    httpContext
                );
                return StatusCode(500, new { message = "Ocorreu um erro interno ao consumir o link de acesso." });
            }
        }

        [AllowAnonymous]
        [HttpPost("SetActiveContext")]
        public async Task<IActionResult> SetActiveContext([FromBody] SetActiveContextCommand command, CancellationToken cancellationToken)
        {
            try
            {
                var currentSession = _currentSessionContextAccessor.GetCurrent();
                if (!currentSession.IsAuthenticated || string.IsNullOrWhiteSpace(currentSession.UserId))
                    return Unauthorized(AuthError(AuthErrorCodes.SessionInvalid, "Sessão inválida ou expirada."));

                var result = await _authenticationApplicationService.SetActiveContextAsync(
                    currentSession.UserId,
                    command,
                    cancellationToken);

                if (result.ShouldIssueCookie)
                {
                    Response.Cookies.Append("authToken", result.Token, BuildAuthCookieOptions(result.ExpiresAtUtc));
                }

                return Ok(new
                {
                    token = result.Token,
                    isAuthenticated = result.Response.IsAuthenticated,
                    session = result.Response.Session
                });
            }
            catch (AuthException ex)
            {
                return AuthErrorResult(ex);
            }
            catch (Exception ex)
            {
                var httpContext = _httpContextAccessor.HttpContext;
                await ErrorLoggerService.LogErrorAsync(
                    _unitOfWork,
                    "SetActiveContext",
                    ex.Message,
                    _currentSessionContextAccessor.GetCurrent().UserId,
                    httpContext
                    );
                return StatusCode(500, new { message = "Ocorreu um erro interno ao trocar o contexto ativo." });
            }
        }

        [Authorize]
        [HttpPost("Logout")]
        public IActionResult Logout()
        {
            Response.Cookies.Append("authToken", string.Empty, BuildAuthCookieOptions(DateTime.UtcNow.AddDays(-1)));

            return Ok(new { success = true });
        }

        private CookieOptions BuildAuthCookieOptions(DateTimeOffset? expires)
        {
            return new CookieOptions
            {
                HttpOnly = true,
                Secure = _webHostEnvironment.IsProduction(),
                SameSite = _webHostEnvironment.IsProduction() ? SameSiteMode.None : SameSiteMode.Lax,
                Path = "/",
                Expires = expires
            };
        }

        private static AuthErrorResponseDto AuthError(string code, string message)
        {
            return new AuthErrorResponseDto
            {
                Code = code,
                Message = message
            };
        }

        private ObjectResult AuthErrorResult(AuthException ex)
        {
            var statusCode = ex.Code switch
            {
                AuthErrorCodes.NoMembership => StatusCodes.Status403Forbidden,
                AuthErrorCodes.ScopeForbidden => StatusCodes.Status403Forbidden,
                AuthErrorCodes.NoContext => StatusCodes.Status403Forbidden,
                _ => StatusCodes.Status401Unauthorized
            };

            return StatusCode(statusCode, ex.ToResponse());
        }
    }
}
