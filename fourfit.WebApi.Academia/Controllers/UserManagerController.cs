using AutoMapper;
using fourfit.Core.Auth.Exceptions;
using fourfit.Core.Auth.Operational;
using fourfit.Domain.Entities.Account;
using fourfit.Domain.Enumerables;
using fourfit.Domain.Intefaces;
using fourfit.Domain.MessagesErros;
using fourfit.Domain.Services;
using fourfit.WebApi.Academia.ViewModels;
using fourfit.WebApi.Academia.ViewModels.Usuarios;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace fourfit.WebApi.Academia.Controllers
{
    [Route("api/v1/[controller]")]
    [ApiController]
    public class UserManagerController : ControllerBase
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IOperationalContextService _operationalContextService;

        public UserManagerController(
            IUnitOfWork unitOfWork,
            IMapper mapper,
            IHttpContextAccessor httpContextAccessor,
            IOperationalContextService operationalContextService)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _httpContextAccessor = httpContextAccessor;
            _operationalContextService = operationalContextService;
        }

        [HttpPost("CreateNewRoles")]
        public async Task<IActionResult> CreateNewRoles([FromBody] CreateRolesViewModel model)
        {
            try
            {
                if (model.Name == null || string.IsNullOrEmpty(model.Name))
                {
                    return BadRequest(ErrorMessages.CustomMessage("O Nome do papel é obrigatório"));
                }

                var mapper = _mapper.Map<Roles>(model);
                mapper.Name = model.Name.Trim();
                mapper.NormalizedName = model.Name.Trim().ToUpper();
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
                throw;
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
                throw;
            }
        }

        [HttpGet("GetRolesAll")]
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
                throw;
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
                throw;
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
                throw;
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

        [Authorize]
        [HttpGet("BuscarUsuariosPorNome")]
        public async Task<IActionResult> BuscarUsuariosPorNome(
            [FromQuery] string nome,
            [FromQuery] int? empresaId = null,
            [FromQuery] int? estabelecimentoId = null)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(nome))
                    return BadRequest(new { message = "Informe um nome para busca." });

                if ((empresaId.HasValue && empresaId.Value > 0) ||
                    (estabelecimentoId.HasValue && estabelecimentoId.Value > 0))
                {
                    var operationalContext = await _operationalContextService.RequireActiveAsync(
                        empresaId,
                        estabelecimentoId);

                    empresaId = operationalContext.ActiveEmpresaId;
                    estabelecimentoId = operationalContext.ActiveEstabelecimentoId;
                }

                var usuarios = await _unitOfWork.UsuariosTipoServicosRepository.BuscarUsuariosPorNome(
                    nome,
                    empresaId,
                    estabelecimentoId);

                return Ok(usuarios.Select(user => new
                {
                    id = user.Id,
                    primeiroNome = user.PrimeiroNome,
                    ultimoNome = user.UltimoNome,
                    email = user.Email,
                    empresaId = user.EmpresaId,
                    estabelecimentoId = user.EstabelecimentoId
                }));
            }
            catch (AuthException ex)
            {
                return this.ToAuthError(ex);
            }
        }

        [Authorize]
        [HttpPost("CadastrarUsuarioSecundario")]
        public async Task<IActionResult> CadastrarUsuarioSecundario(
            [FromBody] CadastroUsuarioSecundarioViewModel model)
        {
            try
            {
                if (model == null)
                    return BadRequest(new { message = "Dados do usuario sao obrigatorios." });

                var operationalContext = await _operationalContextService.RequireActiveAsync(
                    model.EmpresaId,
                    model.EstabelecimentoId);

                if (!UsuarioPodeGerenciarCadastros(operationalContext.ActiveProfile))
                    return Forbid();

                if (string.IsNullOrWhiteSpace(model.PrimeiroNome) ||
                    string.IsNullOrWhiteSpace(model.UltimoNome) ||
                    string.IsNullOrWhiteSpace(model.Email) ||
                    string.IsNullOrWhiteSpace(model.Senha) ||
                    string.IsNullOrWhiteSpace(model.ConfirmeSenha))
                {
                    return BadRequest(new { message = "Preencha todos os dados obrigatorios do usuario." });
                }

                if (!string.Equals(model.Senha, model.ConfirmeSenha, StringComparison.Ordinal))
                    return BadRequest(new { message = "As senhas nao conferem." });

                var email = model.Email.Trim();
                var usuarioExistente = await _unitOfWork.UsuariosRepository.FindUserByEmailAsync(email);
                if (usuarioExistente != null)
                    return Conflict(new { message = "Ja existe um usuario cadastrado com este e-mail." });

                var usuario = new Usuarios
                {
                    PrimeiroNome = model.PrimeiroNome.Trim(),
                    UltimoNome = model.UltimoNome.Trim(),
                    Email = email,
                    UserName = email,
                    GenerosId = model.GenerosId,
                    DataCadastro = DateTime.Now,
                    TipoContaId = (int)TipoContaEnum.ALFA,
                    PasswordHash = model.Senha,
                    EmpresaId = operationalContext.ActiveEmpresaId,
                    EstabelecimentoId = operationalContext.ActiveEstabelecimentoId
                };

                var createResult = await _unitOfWork.UsuariosRepository.CreateUserAsync(usuario, model.Senha);
                if (!createResult.Succeeded)
                {
                    var descricaoErro = createResult.Errors.FirstOrDefault()?.Description
                        ?? "Nao foi possivel cadastrar o usuario.";

                    return BadRequest(new { message = descricaoErro });
                }

                var rolesDisponiveis = await _unitOfWork.UserManagerRepository.GetAllRoles();
                var roleVisitanteExiste = rolesDisponiveis?.Any(role =>
                    string.Equals(role.Name, "VISITANTE", StringComparison.OrdinalIgnoreCase)) == true;

                if (!roleVisitanteExiste)
                {
                    await _unitOfWork.UsuariosRepository.DeleteUserAsync(usuario);
                    return BadRequest(new { message = "A role VISITANTE nao esta cadastrada no sistema." });
                }

                var roleResult = await _unitOfWork.UsuariosRepository.AddToRoleAsync(usuario, "VISITANTE");
                if (!roleResult.Succeeded)
                {
                    await _unitOfWork.UsuariosRepository.DeleteUserAsync(usuario);

                    var descricaoErroRole = roleResult.Errors.FirstOrDefault()?.Description
                        ?? "Nao foi possivel atribuir a role VISITANTE ao usuario.";

                    return BadRequest(new { message = descricaoErroRole });
                }

                return Ok(new
                {
                    success = true,
                    message = "Usuario secundario cadastrado com sucesso.",
                    data = new
                    {
                        userId = usuario.Id,
                        primeiroNome = usuario.PrimeiroNome,
                        ultimoNome = usuario.UltimoNome,
                        email = usuario.Email,
                        empresaId = usuario.EmpresaId,
                        estabelecimentoId = usuario.EstabelecimentoId
                    }
                });
            }
            catch (AuthException ex)
            {
                return this.ToAuthError(ex);
            }
            catch (Exception ex)
            {
                var httpContext = _httpContextAccessor.HttpContext;
                await ErrorLoggerService.LogErrorAsync(
                    _unitOfWork,
                    "UserManagerController / CadastrarUsuarioSecundario",
                    ex.Message,
                    null,
                    httpContext
                    );

                return StatusCode(500, new { message = "Erro interno no servidor." });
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
                throw;
            }
        }

        [HttpPost("CadastrarRolesToUser")]
        public async Task<IActionResult> CadastrarRolesToUser(string UserId, string Roles)
        {
            var user = await _unitOfWork.UserManagerRepository.RegisterRolesToUser(UserId, Roles);

            if (user == null)
            {
                return NotFound();
            }

            return Ok(user);
        }

        private static bool UsuarioPodeGerenciarCadastros(string? activeProfile)
        {
            if (string.IsNullOrWhiteSpace(activeProfile))
                return false;

            return new[]
            {
                "ADMINISTRADOR_EMPRESA",
                "ADMINISTRADOR_ACADEMIA",
                "ADMIN_EMPRESA",
                "GERENTE",
                "MANAGER",
                "POWERUSER"
            }.Contains(activeProfile, StringComparer.OrdinalIgnoreCase);
        }
    }
}
