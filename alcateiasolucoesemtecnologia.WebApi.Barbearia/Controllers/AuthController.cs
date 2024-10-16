using alcateiasolucoesemtecnologia.Domain.Entities;
using alcateiasolucoesemtecnologia.Domain.Entities.Account;
using alcateiasolucoesemtecnologia.Domain.Enumerables;
using alcateiasolucoesemtecnologia.Domain.Intefaces;
using alcateiasolucoesemtecnologia.Domain.MessagesErros;
using alcateiasolucoesemtecnologia.Domain.Services;
using alcateiasolucoesemtecnologia.WebApi.Barbearia.ViewModels;
using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.IdentityModel.Tokens.Jwt;
using System.Text.Json;


namespace alcateiasolucoesemtecnologia.WebApi.Barbearia.Controllers
{
    [Route("api/v1/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public AuthController(IUnitOfWork unitOfWork, 
            IMapper mapper, 
            IHttpContextAccessor httpContextAccessor
            
            )
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _httpContextAccessor = httpContextAccessor;
        }
        [AllowAnonymous]
        [HttpPost("SignUp")]
        public async Task<IActionResult> SignUp(UsuariosSignUpViewModels models)
        {
            try
            {
               
                var mapper = _mapper.Map<Usuarios>(models);
                var ExistUser = await _unitOfWork.UsuariosRepository.FindUserByEmailAsync(models.Email);
                if (ExistUser == null) {
                    mapper.DataCadastro = DateTime.Now;
                    mapper.TipoContaId = (int)TipoContaEnum.GUEST;
                    mapper.PasswordHash = models.Senha;
                    mapper.UserName = models.Email;

                    if(models.Senha != models.ConfirmeSenha)
                    {
                        return BadRequest(ErrorMessages.CustomMessage("As senhas não conferem"));
                    }

                    var result = await _unitOfWork.UsuariosRepository.CreateUserAsync(mapper, models.Senha);
                    if (result.Succeeded) {

                        var token = await _unitOfWork.UsuariosRepository.GenerateEmailConfirmationTokenAsync(mapper);
                    }
                    else
                    {
                        foreach(var erro in result.Errors)
                        {
                            return BadRequest(ErrorMessages.CustomMessage(erro.Description));
                        }
                    }
                    return Ok($"Usuário {models.PrimeiroNome}, cadastrado com sucesso!");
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
                    return BadRequest(ErrorMessages.CustomMessage("Usuário já existe"));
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
            return BadRequest();
        }
        [HttpPost("SignIn")]
        public async Task<IActionResult> SignIn(UsuariosSignInViewModel model)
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
                    return Unauthorized(ErrorMessages.CustomMessage("Usuário não autorizado! Usuário não encontrado!"));
                }
                if (!await _unitOfWork.UsuariosRepository.IsEmailConfirmedAsync(ckeckUser))
                {
                    return Unauthorized("E-mail não confirmado.");
                }
                var result = await _unitOfWork.UsuariosRepository.SignInManager(mapper, model.Password);
                if (result.Succeeded)
                {
                    var token = await _unitOfWork.GenerateJwtTokenrRepository.CreateToken(mapper); //GenerateJwtToken(user);
                    var tokenHandler = new JwtSecurityTokenHandler();
                    var jsonToken = tokenHandler.ReadToken(token) as JwtSecurityToken;
                    return Ok(
                        new {
                            token = token,
                            TokenExpiraEm = jsonToken?.ValidTo,
                            UserName = model.UserName,
                            Name = ckeckUser.PrimeiroNome
                        });
                }
                if (result.IsLockedOut)
                {
                    return Unauthorized("Conta bloqueada. Tente novamente mais tarde.");
                }
                return Unauthorized();
            }
            catch (Exception ex)
            {

            }
            return BadRequest();
        }
        [HttpPost("ChangePassWord")]
        public async Task<IActionResult> ChangePassword()
        {
            try
            {
                return Ok();
            }
            catch (Exception ex)
            {

            }
            return BadRequest();
        }
        [HttpPost("ForgotPassword")]
        public async Task<IActionResult> ForgotPassword()
        {
            try
            {
                return Ok();
            }
            catch (Exception ex)
            {

            }
            return BadRequest();
        }

        [HttpGet("GetRoles")]
        public async Task<IActionResult> GetRoles(string Id)
        {
            try
             {
               
               
                var result = await _unitOfWork.UsuariosRepository.GetRolesAsync(new Usuarios
                {
                    Id = Id
                });
                return Ok(result);
            }
            catch (Exception ex)
            {

            }
            return BadRequest();
        }

        [HttpGet("GetUserById")]
        public async Task<IActionResult> GetUserById(string Id)
        {
            try
            {
                var result = await _unitOfWork.UsuariosRepository.FindUserByIdAsync(Id);
                return Ok(result);
            }
            catch (Exception ex)
            {

            }
            return BadRequest();
        }

    }
}
