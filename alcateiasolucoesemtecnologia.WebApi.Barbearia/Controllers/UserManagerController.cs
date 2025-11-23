using alcateiasolucoesemtecnologia.Domain.Entities.Account;
using alcateiasolucoesemtecnologia.Domain.Intefaces;
using alcateiasolucoesemtecnologia.Domain.MessagesErros;
using alcateiasolucoesemtecnologia.Domain.Services;
using alcateiasolucoesemtecnologia.WebApi.Barbearia.ViewModels;
using alcateiasolucoesemtecnologia.WebApi.Barbearia.ViewModels.Usuarios;
using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace alcateiasolucoesemtecnologia.WebApi.Barbearia.Controllers
{
    [Route("api/v1/[controller]")]
    [ApiController]
    public class UserManagerController : ControllerBase
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly IHttpContextAccessor _httpContextAccessor;


        public UserManagerController(IUnitOfWork unitOfWork,
            IMapper mapper,
            IHttpContextAccessor httpContextAccessor

            )
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _httpContextAccessor = httpContextAccessor;

        }
        [HttpPost("CreateNewRoles")]
       // [CustomAuthorizationFilterAttribute("Admin")]
        public async Task<IActionResult> CreateNewRoles([FromBody] CreateRolesViewModel model)
        {
            try
            {
                if (model.Name == null || string.IsNullOrEmpty(model.Name))
                {
                    return BadRequest(ErrorMessages.CustomMessage("O Nome do papel é obrigatório"));
                }
                var mapper = _mapper.Map<Roles>(model);
                string texto = model.Name;
                mapper.Name = char.ToUpper(texto[0]) + texto.Substring(1).ToLower();
                mapper.NormalizedName = model.Name.ToUpper();
                string message = await _unitOfWork.UserManagerRepository.AddNewRoles(mapper);
                if (message.Contains("Sucesso"))
                {
                    return Ok("Role cadastrada com sucesso!");
                }
                else if (message.Contains("Já existe"))
                {
                    return Conflict(new { menssage = message });
                }
                else
                {
                    return BadRequest(new { mensagem = message });
                }

            }
            catch (Exception ex)
            {
                var httpContext = _httpContextAccessor.HttpContext;
                await ErrorLoggerService.LogErrorAsync(
                    _unitOfWork,
                    "UserManagerController / CreateNewRoles",
                    ex.Message,
                    null,
                    httpContext
                    );
                throw ex;
            }

        }
        [HttpDelete("DeleteRoles")]
        [CustomAuthorizationFilterAttribute("Admin")]
        public async Task<IActionResult> DeleteRoles([FromBody] DeleteRolesViewModel model)
        {
            try
            {
                if (model.Id == null || string.IsNullOrEmpty(model.Id))
                {
                    return BadRequest(ErrorMessages.CustomMessage("O Id do papel é obrigatório"));
                }

                var mapper = _mapper.Map<Roles>(model);
                string message = await _unitOfWork.UserManagerRepository.DeleteRoles(mapper);
                if (message.Contains("Sucesso"))
                {
                    return Ok("Papel excluido com sucesso!");
                }
                else if (message.Contains("Papel não existe"))
                {
                    return Conflict(new { menssage = message });
                }
                else
                {
                    return BadRequest(new { mensagem = message });
                }


            }
            catch (Exception ex)
            {

                var httpContext = _httpContextAccessor.HttpContext;
                await ErrorLoggerService.LogErrorAsync(
                    _unitOfWork,
                    "UserManagerController / DeleteRoles",
                    ex.Message,
                    null,
                    httpContext
                    );
                throw ex;
            }
        }
        [HttpGet("GetRolesAll")]
        //[CustomAuthorizationFilterAttribute("Admin")]
        public async Task<IActionResult> GetRolesAll()
        {
            try
            {
                var result = await _unitOfWork.UserManagerRepository.GetAllRoles();
                if (result.Any())
                {
                    return Ok(result.ToList());
                }
                return NotFound(ErrorMessages.NotFound);
            }
            catch (Exception ex)
            {
                var httpContext = _httpContextAccessor.HttpContext;
                await ErrorLoggerService.LogErrorAsync(
                    _unitOfWork,
                    "UserManagerController / GetRolesAll",
                    ex.Message,
                    null,
                    httpContext
                    );
                throw ex;
            }
        }
        [HttpPut("AtivarUsuarios")]
        [CustomAuthorizationFilterAttribute("Admin")]
        public async Task<IActionResult> AtivarUsuarios(ConfirmEmailViewModel model)
        {
            try
            {

                var mapper = _mapper.Map<Usuarios>(model);
                await _unitOfWork.ValidatedEmailRepository.IsValidated(mapper);
                return Ok(ErrorMessages.CustomMessage("Usuário ativado com sucesso."));
            }
            catch (Exception ex)
            {
                var httpContext = _httpContextAccessor.HttpContext;
                await ErrorLoggerService.LogErrorAsync(
                    _unitOfWork,
                    "UserManagerController / GetRolesAll",
                    ex.Message,
                    null,
                    httpContext
                    );
                throw ex;
            }
        }

        [HttpPut("DesativarUsuarios")]
        [CustomAuthorizationFilterAttribute("Admin")]
        public async Task<IActionResult> DesativarUsuarios(ConfirmEmailViewModel model)
        {
            try
            {
                var mapper = _mapper.Map<Usuarios>(model);
                await _unitOfWork.ValidatedEmailRepository.IsInvalidated(mapper);
                return Ok(ErrorMessages.CustomMessage("Usuário desativado com sucesso."));
            }
            catch (Exception ex)
            {
                var httpContext = _httpContextAccessor.HttpContext;
                await ErrorLoggerService.LogErrorAsync(
                    _unitOfWork,
                    "UserManagerController / GetRolesAll",
                    ex.Message,
                    null,
                    httpContext
                    );
                throw ex;
            }
        }
        [HttpGet("ObterRolesPorId")]
        public async Task<IActionResult> ObterRolesPorId(string userId)
        {
            var user = await _unitOfWork.UsuariosRepository.FindUserById(userId);
            if (user != null)
            {
                var roles = await _unitOfWork.UsuariosRepository.GetRoles(user);
                if (roles.Count > 0)
                {
                    return Ok(roles);
                }
                else
                {
                    return NotFound(new { message = "Nenhum papel encontrado." });
                }


            }
            else
            {
                return NotFound(new { message = "Nenhum resultado encontrado." });
            }


        }
        [HttpGet("ObterUser")]
        public async Task<IActionResult> ObterUser(string email)
        {
            var user = await _unitOfWork.UsuariosRepository.FindUserByEmailAsync(email);
            if (user != null)
            {
                var model = new UsuarioRetornoViewModel
                {
                    Id = user.Id,
                    PrimeiroNome = user.PrimeiroNome,
                    UltimoNome = user.UltimoNome,
                    Email = user.Email
                    
                };
                return Ok(model);
            }
            else
            {
                return NotFound(new { message = "Nenhum resultado encontrado." });
            }


        }
        [HttpPut("DeletarUsuarios")]
        [CustomAuthorizationFilterAttribute("Admin")]
        public async Task<IActionResult> DeletarUsuarios(ConfirmEmailViewModel usuarios)
        {
            try
            {
                var mapper = _mapper.Map<Usuarios>(usuarios);
                await _unitOfWork.ValidatedEmailRepository.Delete(mapper);
                return Ok(new { message = ErrorMessages.CustomMessage("Usuário deletado com sucesso.") });
            }
            catch (Exception ex)
            {
                var httpContext = _httpContextAccessor.HttpContext;
                await ErrorLoggerService.LogErrorAsync(
                    _unitOfWork,
                    "UserManagerController / DeletarUsuarios",
                    ex.Message,
                    null,
                    httpContext
                    );
                throw ex;
            }
        }
        [HttpPost("CadastrarRolesToUser")]
        public async Task<IActionResult> CadastrarRolesToUser(string UserId, string Roles)
        {
            var user = await _unitOfWork.UserManagerRepository.RegisterRolesToUser(UserId, Roles);

            if (user == null) { 
             return NotFound();
            }

            return Ok(user);
        }

    }
}
