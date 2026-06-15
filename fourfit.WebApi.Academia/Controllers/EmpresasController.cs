using AutoMapper;
using fourfit.Core.Auth.Contracts;
using fourfit.Domain.Auth.Session;
using fourfit.Domain.Entities;
using fourfit.Domain.Intefaces;
using fourfit.WebApi.Academia.ViewModels.Empresas;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace fourfit.WebApi.Academia.Controllers
{
    //[Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    [Route("api/v1/[controller]")]
    [ApiController]
    public class EmpresasController : ControllerBase
    {
        private readonly ILogger<EmpresasController> _logger;
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogsErrorRepository _logsErrorRepository;
        private readonly IMapper _mapper;
        private readonly ICurrentSessionContextAccessor _currentSessionContextAccessor;

        public EmpresasController(
            ILogger<EmpresasController> logger,
            IUnitOfWork unitOfWork,
            ILogsErrorRepository logsErrorRepository,
            IMapper mapper,
            ICurrentSessionContextAccessor currentSessionContextAccessor)
        {
            _logger = logger;
            _unitOfWork = unitOfWork;
            _logsErrorRepository = logsErrorRepository;
            _mapper = mapper;
            _currentSessionContextAccessor = currentSessionContextAccessor;
        }

        [HttpGet("ObterEmpresaComEstabelecimentos")]
        public async Task<IActionResult> ObterEmpresaComEstabelecimentos(string UserId, bool isAtivoEmpresa, bool isAtivoEstabelecimento)
        {
            try
            {
                var response = await _unitOfWork.EmpresasRepository.BuscarEmpresa_Estabelecimentos(UserId, isAtivoEmpresa, isAtivoEstabelecimento);

                if (response == null)
                    return NoContent();
                return Ok(response);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao buscar a empresa.");
                await _logsErrorRepository.Register(new LogsError
                {
                    DataLog = DateTime.Now,
                    Message = ex.Message
                });
                return StatusCode(500, "Erro interno no servidor.");
            }
        }

        [HttpPost("CadastrarEmpresa")]
        public async Task<IActionResult> CadastrarEmpresa([FromBody] EmpresaViewModel model)
        {
            try
            {
                if (model == null)
                    return BadRequest(new { message = "Dados da empresa são obrigatórios." });

                if (string.IsNullOrWhiteSpace(model.UserId)
                    || string.IsNullOrWhiteSpace(model.ProprietarioNome)
                    || string.IsNullOrWhiteSpace(model.RazaoSocial)
                    || string.IsNullOrWhiteSpace(model.CNPJ)
                    || string.IsNullOrWhiteSpace(model.Telefone)
                    || string.IsNullOrWhiteSpace(model.Email))
                {
                    return BadRequest(new { message = "Preencha todos os dados obrigatórios da empresa." });
                }

                if (model.Estabelecimento == null
                    || string.IsNullOrWhiteSpace(model.Estabelecimento.NomeFantasia)
                    || string.IsNullOrWhiteSpace(model.Estabelecimento.RazaoSocial)
                    || string.IsNullOrWhiteSpace(model.Estabelecimento.CNPJ)
                    || string.IsNullOrWhiteSpace(model.Estabelecimento.Telefone)
                    || string.IsNullOrWhiteSpace(model.Estabelecimento.Email))
                {
                    return BadRequest(new { message = "Preencha todos os dados obrigatórios do primeiro estabelecimento." });
                }

                if (model.EnderecoEstabelecimento == null
                    || string.IsNullOrWhiteSpace(model.EnderecoEstabelecimento.Cep)
                    || string.IsNullOrWhiteSpace(model.EnderecoEstabelecimento.Rua)
                    || model.EnderecoEstabelecimento.Numero <= 0
                    || string.IsNullOrWhiteSpace(model.EnderecoEstabelecimento.Bairro)
                    || string.IsNullOrWhiteSpace(model.EnderecoEstabelecimento.Cidade)
                    || string.IsNullOrWhiteSpace(model.EnderecoEstabelecimento.Estado))
                {
                    return BadRequest(new { message = "Preencha todos os dados obrigatórios do endereço do estabelecimento." });
                }

                var empresaExistente = await _unitOfWork.EmpresasRepository.BuscarPorUser(model.UserId);
                if (empresaExistente != null)
                {
                    return Conflict(new
                    {
                        message = "Este usuário já possui uma empresa cadastrada.",
                        empresaId = empresaExistente.EmpresaId
                    });
                }

                var empresa = _mapper.Map<Empresas>(model);
                empresa.Ativo = true;

                var estabelecimento = _mapper.Map<Estabelecimentos>(model.Estabelecimento);
                estabelecimento.Ativo = true;

                var endereco = _mapper.Map<EnderecoEstabelecimentos>(model.EnderecoEstabelecimento);

                var empresaId = await _unitOfWork.EmpresasRepository.Cadastrar(empresa);
                if (empresaId <= 0)
                    return BadRequest(new { message = "Houve um erro ao cadastrar a empresa." });

                var enderecoId = await _unitOfWork.EnderecoEstabelecimentoRepository.CadastrarRetornoId(endereco);
                if (enderecoId <= 0)
                    return BadRequest(new { message = "Houve um erro ao cadastrar o endereço do estabelecimento." });

                estabelecimento.EmpresaId = empresaId;
                estabelecimento.EnderecoEstabelecimentosId = enderecoId;
                await _unitOfWork.EstabelecimentosRepository.Cadastrar(estabelecimento);

                var usuario = await _unitOfWork.UsuariosRepository.FindUserById(model.UserId);
                if (usuario != null)
                {
                    var rolesUsuario = await _unitOfWork.UsuariosRepository.GetRoles(usuario);
                    if (rolesUsuario.Contains("ADMINISTRADOR_EMPRESA"))
                    {
                        await _unitOfWork.UsuariosRepository.RemoveFromRoleAsync(
                            usuario,
                            "ADMINISTRADOR_EMPRESA"
                        );
                    }

                    if (!rolesUsuario.Contains("ADMINISTRADOR_ACADEMIA"))
                    {
                        var resultadoRole = await _unitOfWork.UsuariosRepository.AddToRoleAsync(
                            usuario,
                            "ADMINISTRADOR_ACADEMIA"
                        );

                        if (!resultadoRole.Succeeded)
                        {
                            var descricaoErroRole = resultadoRole.Errors.FirstOrDefault()?.Description
                                ?? "Nao foi possivel promover o usuario para administrador da academia.";

                            await _logsErrorRepository.Register(new LogsError
                            {
                                DataLog = DateTime.Now,
                                Message = descricaoErroRole
                            });
                        }
                    }
                }

                return Ok(new
                {
                    message = "Empresa cadastrada com sucesso.",
                    empresaId,
                    estabelecimentoId = estabelecimento.EstabelecimentoId
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao cadastrar empresa.");
                await _logsErrorRepository.Register(new LogsError
                {
                    DataLog = DateTime.Now,
                    Message = ex.Message
                });
                return StatusCode(500, new { message = "Erro interno no servidor." });
            }
        }

        [HttpPut("AdicionarAlterarLogo")]
        public async Task<IActionResult> AdicionarAlterarLogo(EmpresaLogoViewModel model)
        {
            try
            {
                var empresa = await _unitOfWork.EmpresasRepository.BuscarPorId(model.EmpresaId);
                if (empresa == null)
                    return NotFound("Nenhum dados encontrado");

                empresa.Logo = model.Logo;
                await _unitOfWork.EmpresasRepository.Atualizar(empresa);
                await _unitOfWork.CommitAsync();

                return Ok("Logo atualizado com sucesso");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message, "Erro ao Adicionar o Logo da Empresa");
                await _logsErrorRepository.Register(new LogsError
                {
                    DataLog = DateTime.Now,
                    Message = ex.Message
                });
                return StatusCode(500, "Erro interno no servidor.");
            }
        }

        [HttpGet("BuscarEmpresa")]
        [Authorize]
        public async Task<IActionResult> BuscarEmpresa([FromQuery] string? razaoSocial, [FromQuery] string? proprietarioNome)
        {
            try
            {
                var empresas = await _unitOfWork.EmpresasRepository.BuscarEmpresaVisitantes(razaoSocial, proprietarioNome);
                if (empresas == null)
                    return NotFound("Nenhuma empresa encontrada.");
                return Ok(empresas);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message, "Erro ao buscar os dados da Empresa");
                await _logsErrorRepository.Register(new LogsError
                {
                    DataLog = DateTime.Now,
                    Message = ex.Message
                });
                return StatusCode(500, "Erro interno no servidor.");
            }
        }

        [AllowAnonymous]
        [HttpGet("Active")]
        public async Task<IActionResult> ObterEmpresaAtiva(CancellationToken cancellationToken)
        {
            try
            {
                var currentSession = _currentSessionContextAccessor.GetCurrent();
                if (!currentSession.IsAuthenticated)
                {
                    return Unauthorized(new AuthErrorResponseDto
                    {
                        Code = AuthErrorCodes.SessionInvalid,
                        Message = "Sessão inválida ou expirada."
                    });
                }

                var activeEmpresaId = currentSession.ActiveEmpresaId;
                var activeEstabelecimentoId = currentSession.ActiveEstabelecimentoId;

                if (!activeEmpresaId.HasValue && !string.IsNullOrWhiteSpace(currentSession.UserId))
                {
                    var empresaDoUsuario = await _unitOfWork.EmpresasRepository.BuscarPorUser(currentSession.UserId);
                    if (empresaDoUsuario != null && empresaDoUsuario.Ativo == true)
                    {
                        activeEmpresaId = empresaDoUsuario.EmpresaId;
                    }
                }

                if (!activeEmpresaId.HasValue)
                {
                    return Conflict(new AuthErrorResponseDto
                    {
                        Code = AuthErrorCodes.NoContext,
                        Message = "Nenhuma empresa ativa foi definida para a sessão atual."
                    });
                }

                var empresaAtiva = await _unitOfWork.EmpresasRepository.BuscarEmpresaAtivaAsync(
                    activeEmpresaId.Value,
                    activeEstabelecimentoId,
                    cancellationToken);

                if (empresaAtiva == null)
                {
                    return Conflict(new AuthErrorResponseDto
                    {
                        Code = AuthErrorCodes.NoContext,
                        Message = "A empresa ativa da sessão não é válida no contexto atual."
                    });
                }

                if (activeEstabelecimentoId.HasValue &&
                    (empresaAtiva.Estabelecimentos == null || !empresaAtiva.Estabelecimentos.Any()))
                {
                    return Conflict(new AuthErrorResponseDto
                    {
                        Code = AuthErrorCodes.NoContext,
                        Message = "A unidade ativa da sessão não pertence à empresa ativa."
                    });
                }

                return Ok(empresaAtiva);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao buscar a empresa ativa da sessão.");
                await _logsErrorRepository.Register(new LogsError
                {
                    DataLog = DateTime.Now,
                    Message = ex.Message
                });
                return StatusCode(500, new { message = "Erro interno no servidor." });
            }
        }
    }
}
