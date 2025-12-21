using alcateiasolucoesemtecnologia.Domain.Entities;
using alcateiasolucoesemtecnologia.Domain.Intefaces;
using alcateiasolucoesemtecnologia.WebApi.Barbearia.ViewModels.Empresas;
using AutoMapper;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace alcateiasolucoesemtecnologia.WebApi.Barbearia.Controllers
{
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    [Route("api/v1/[controller]")]
    [ApiController]
    public class EmpresasController : ControllerBase
    {
        private readonly ILogger<EmpresasController> _logger;
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogsErrorRepository _logsErrorRepository;
        private readonly IMapper _mapper;

        public EmpresasController(
            ILogger<EmpresasController> logger,
            IUnitOfWork unitOfWork,
            ILogsErrorRepository logsErrorRepository,
            IMapper mapper)
        {
            _logger = logger;
            _unitOfWork = unitOfWork;
            _logsErrorRepository = logsErrorRepository;
            _mapper = mapper;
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
        public async Task<IActionResult> CadastrarEmpresa(EmpresaViewModel model)
        {
            try
            {

                if (model == null)
                    return BadRequest(ModelState);

                var mapper = _mapper.Map<Empresas>(model);
                var estabelecimento = _mapper.Map<Estabelecimentos>(model.Estabelecimento);
                var endereco = _mapper.Map<EnderecoEstabelecimentos>(model.EnderecoEstabelecimento);

                if (mapper == null)
                    return BadRequest("Dados da Empresa, Estabelecimento ou Endereço não podem estarem vazios. Preencham todos os campos e tente novamente.");
                int EmpresaId = 0;
                var existeEmpresa = await _unitOfWork.EmpresasRepository.BuscarPorUser(model.UserId);
                if (existeEmpresa == null)
                {
                    mapper.Ativo = true;
                    EmpresaId = await _unitOfWork.EmpresasRepository.Cadastrar(mapper);
                }
                else
                {
                    EmpresaId = existeEmpresa.EmpresaId;
                }

                if (estabelecimento != null || endereco != null)
                {
                    int EnderecoId = await _unitOfWork.EnderecoEstabelecimentoRepository.CadastrarRetornoId(endereco);

                    if (EmpresaId <= 0)
                        return BadRequest("Houve um erro ao cadastrar a Empresa");
                    if (EnderecoId <= 0)
                        return BadRequest("Houve um erro ao cadastrar o Endereço");

                    if (EmpresaId > 0 && EnderecoId > 0)
                    {

                        estabelecimento.EmpresaId = EmpresaId;
                        estabelecimento.EnderecoEstabelecimentosId = EnderecoId;
                        await _unitOfWork.EstabelecimentosRepository.Cadastrar(estabelecimento);
                    }
                }


                return Ok("Cadastro efetuado com sucesso");

            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao cadastrar empresa.");
                await _logsErrorRepository.Register(new LogsError
                {
                    DataLog = DateTime.Now,
                    Message = ex.Message
                });
                return StatusCode(500, "Erro interno no servidor.");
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

                if (string.IsNullOrWhiteSpace(razaoSocial) &&
                    string.IsNullOrWhiteSpace(proprietarioNome))
                {
                    var empresas = await _unitOfWork.EmpresasRepository.BuscarTodos();
                    return Ok(empresas);
                }

                var empresa = await _unitOfWork.EmpresasRepository.BuscarEmpresa(razaoSocial, proprietarioNome);

                if (empresa == null)
                    return NotFound("Empresa não encontrada.");

                return Ok(empresa);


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

        
    }
}
