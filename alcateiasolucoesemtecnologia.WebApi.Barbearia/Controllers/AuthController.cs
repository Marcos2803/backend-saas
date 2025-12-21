using alcateiasolucoesemtecnologia.Domain.Constantes;
using alcateiasolucoesemtecnologia.Domain.Entities.Account;
using alcateiasolucoesemtecnologia.Domain.Enumerables;
using alcateiasolucoesemtecnologia.Domain.Intefaces;
using alcateiasolucoesemtecnologia.Domain.Messages;
using alcateiasolucoesemtecnologia.Domain.MessagesErros;
using alcateiasolucoesemtecnologia.Domain.Services;
using alcateiasolucoesemtecnologia.Repositories.Repository;
using alcateiasolucoesemtecnologia.WebApi.Barbearia.ViewModels;
using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.IdentityModel.Tokens.Jwt;
using System.Net;
using System.Security.Claims;


namespace alcateiasolucoesemtecnologia.WebApi.Barbearia.Controllers
{
    [Route("api/v1/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly ILogsErrorRepository _logsErrorRepository;
        private readonly SignInManager<Usuarios> _signInManager;
        private readonly IWebHostEnvironment _webHostEnvironment;

        public AuthController(IUnitOfWork unitOfWork,
            IMapper mapper,
            IHttpContextAccessor httpContextAccessor,
            ILogsErrorRepository logsErrorRepository,
            SignInManager<Usuarios> signInManager,
            IWebHostEnvironment webHostEnvironment
            )
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _httpContextAccessor = httpContextAccessor;
            _logsErrorRepository = logsErrorRepository;
            _signInManager = signInManager;
            _webHostEnvironment = webHostEnvironment;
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
                    mapper.DataCadastro = DateTime.Now;
                    mapper.TipoContaId = (int)TipoContaEnum.ALFA;
                    mapper.PasswordHash = models.Senha;
                    mapper.UserName = models.Email;

                    if (models.Senha != models.ConfirmeSenha)
                    {
                        return BadRequest(new { message = ErrorMessages.CustomMessage("As senhas não conferem") });
                    }

                    var result = await _unitOfWork.UsuariosRepository.CreateUserAsync(mapper, models.Senha);
                    if (result.Succeeded)
                    {

                        var token = await _unitOfWork.UsuariosRepository.GenerateEmailConfirmationTokenAsync(mapper);
                        var enviarEmail = new EnviarEmailAgendamentosServices(
                                         fromEmail: EmailServer.FROM_EMAIL,
                                         fromPassword: EmailServer.FROM_PASS
                                     );

                        var teste = enviarEmail;

                        var retorno = await enviarEmail.EnviarEmailAsync(
                             NomeCompleto: $"{models.PrimeiroNome} {models.UltimoNome}",
                             destinatario: models.Email,
                             assunto: "Alcateia Barber Shop",
                             mensagem: "Conta criada com sucesso!",
                             _logsErrorRepository
                             );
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
                        "Usuário já existe",
                        ExistUser.Id,
                        httpContext
                        );
                    return BadRequest(new { message = ErrorMessages.CustomMessage("Usuário já existe") });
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
        public async Task<IActionResult> SignIn([FromBody] UsuariosSignInViewModel model)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest("Dados de login inválidos.");
                }
                var mapper = _mapper.Map<Usuarios>(model);
                var ckeckUser = await _unitOfWork.UsuariosRepository.FindUserByEmailAsync(model.UserName);

                if (ckeckUser == null)
                {
                    return Unauthorized(new { message = ErrorMessages.CustomMessage("Usuário não autorizado!") });
                }
                if (!await _unitOfWork.UsuariosRepository.IsEmailConfirmedAsync(ckeckUser))
                {
                    return Unauthorized(new { message = "E-mail não confirmado. Sua conta ainda esta em processo validação. Entre em contado com o administrador." });
                }

                var result = await _unitOfWork.UsuariosRepository.SignInManager(mapper, model.Password);

                if (result.Succeeded)
                {
                    var token = await _unitOfWork.GenerateJwtTokenrRepository.CreateToken(mapper); //GenerateJwtToken(user);
                    var tokenHandler = new JwtSecurityTokenHandler();
                    var jsonToken = tokenHandler.ReadToken(token) as JwtSecurityToken;

                    //PRODUCAO
                    if (_webHostEnvironment.IsProduction())
                    {
                        Response.Cookies.Append("authToken", token, new CookieOptions
                        {
                            HttpOnly = true,
                            Secure = true, // true em produção HTTPS
                            SameSite = SameSiteMode.None, // OBRIGATÓRIO para frontend separado
                            Path = "/",                  // OBRIGATÓRIO
                            Expires = jsonToken?.ValidTo
                        });

                        return Ok(new { success = true });
                    }
                    if (_webHostEnvironment.IsDevelopment())
                    {
                        Response.Cookies.Append("authToken", token, new CookieOptions
                        {
                            HttpOnly = true,
                            Secure = false, // true em produção HTTPS
                            SameSite = SameSiteMode.Lax, // OBRIGATÓRIO para frontend separado
                            Path = "/",                  // OBRIGATÓRIO
                            Expires = jsonToken?.ValidTo
                        });

                        return Ok(
                               new
                               {
                                   //token,

                                   UserName = model.UserName,
                                   Name = $"{ckeckUser.PrimeiroNome} {ckeckUser.UltimoNome}"
                               });

                    }

                    // Em Desenvolvimento

                }
                if (result.IsLockedOut)
                {
                    return Unauthorized(new { message = "Conta bloqueada. Tente novamente mais tarde." });
                }
                return Unauthorized(new { message = "Falha na autenticação. Verifique suas credenciais." });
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
                    var tokenUrl = new { token = token, email = model.Email };
                    return Ok(tokenUrl);
                }
                else
                {
                    return NotFound();
                }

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
                throw ex;
            }
        }
        [HttpPost("ConfirmarEmail")]
        public async Task<IActionResult> ConfirmarEmail(ConfirmEmailViewModel model)
        {
            try
            {
                if (model.Email == null)
                {
                    return BadRequest("Token ou ID de usuário inválido.");
                }
                var email = await _unitOfWork.UsuariosRepository.FindUserByEmailAsync(model.Email);
                if (email == null)
                {
                    return BadRequest("Usuário não encontrado.");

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

                return StatusCode(500, $"Erro ao buscar usuários: {ex.Message}");
            }
        }

        [Authorize]
        [HttpGet("whoami")]
        public IActionResult WhoAmI()
        {
            return Ok(new
            {
                IsAuthenticated = User.Identity?.IsAuthenticated,
                UserId = User.FindFirstValue(ClaimTypes.NameIdentifier),
                Email = User.Identity?.Name,
                Roles = User.FindAll(ClaimTypes.Role).Select(r => r.Value)
            });
        }

        [HttpPost("Token")]
        [AllowAnonymous]
        public async Task<IActionResult> Token([FromBody] UsuariosSignInViewModel model)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest("Dados de login inválidos.");
                }
                var mapper = _mapper.Map<Usuarios>(model);
                var ckeckUser = await _unitOfWork.UsuariosRepository.FindUserByEmailAsync(model.UserName);

                if (ckeckUser == null)
                {
                    return Unauthorized(new { message = ErrorMessages.CustomMessage("Usuário não autorizado!") });
                }
                if (!await _unitOfWork.UsuariosRepository.IsEmailConfirmedAsync(ckeckUser))
                {
                    return Unauthorized(new { message = "E-mail não confirmado. Sua conta ainda esta em processo validação. Entre em contado com o administrador." });
                }

                var result = await _unitOfWork.UsuariosRepository.SignInManager(mapper, model.Password);

                if (result.Succeeded)
                {
                    var token = await _unitOfWork.GenerateJwtTokenrRepository.CreateToken(mapper); //GenerateJwtToken(user);
                    var tokenHandler = new JwtSecurityTokenHandler();
                    var jsonToken = tokenHandler.ReadToken(token) as JwtSecurityToken;


                    // Em Desenvolvimento
                    return Ok(
                        new
                        {
                            token,

                        });
                }
                if (result.IsLockedOut)
                {
                    return Unauthorized(new { message = "Conta bloqueada. Tente novamente mais tarde." });
                }
                return Unauthorized(new { message = "Falha na autenticação. Verifique suas credenciais." });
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

        [Authorize]
        [HttpPost("Logout")]
        public IActionResult Logout()
        {
            Response.Cookies.Append("authToken", "", new CookieOptions
            {
                HttpOnly = true,
                Secure = true,        // true em produção
                SameSite = SameSiteMode.None,
                Path = "/",
                Expires = DateTime.UtcNow.AddDays(-1) // expira imediatamente
            });

            return Ok(new { success = true });
        }

    }
}
