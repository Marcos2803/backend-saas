using alcateiasolucoesemtecnologia.Domain.Entities;
using alcateiasolucoesemtecnologia.Domain.Intefaces;
using alcateiasolucoesemtecnologia.WebApi.Barbearia.ViewModels.Funcionarios;
using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace alcateiasolucoesemtecnologia.WebApi.Barbearia.Controllers
{
    [Route("api/v1/[controller]")]
    [ApiController]
    public class FuncionariosController : ControllerBase
    {
        private readonly ILogger<FuncionariosController> _logger;
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogsErrorRepository _logsErrorRepository;
        private readonly IMapper _mapper;

        public FuncionariosController(ILogger<FuncionariosController> logger, IUnitOfWork unitOfWork,
            ILogsErrorRepository logsErrorRepository,
            IMapper mapper)
        {
            _logger = logger;
            _unitOfWork = unitOfWork;
            _logsErrorRepository = logsErrorRepository;
            _mapper = mapper;
        }
        [HttpPost("Cadastrar")]
        public async Task<IActionResult> Cadastrar(CadastroFuncionarioViewModel model)
        {
            try
            {
                if (!ModelState.IsValid)
                    return BadRequest("Houve um erro. Nenhum dados foi passado");

                var validarFuncionarioParaEmpresa = await _unitOfWork.FuncionariosRepository.BuscarPorEstabelecimentoId(model.EmpresaId);
                var validarEstabelecimento = await _unitOfWork.EstabelecimentosRepository.BuscarEstabelecimentoPorIdEmpresa(model.EstabelecimentoId);
               
                if(validarEstabelecimento.EmpresaId != validarFuncionarioParaEmpresa.EmpresaId)
                    return BadRequest("Estabelecimento não faz parte desta empresa.");
                               
                var mapper = _mapper.Map<Funcionarios>(model);
                mapper.DataCriacao = DateTime.Now;
                mapper.Ativo = true;
                await _unitOfWork.FuncionariosRepository.Cadastrar(mapper);

                return Ok("Funcionario cadastrado com sucesso.");
            }
            catch (Exception ex)
            { 

                _logger.LogError(ex, "Erro ao cadastrar o Funcionarios.");
                await _logsErrorRepository.Register(new LogsError
                {
                    DataLog = DateTime.Now,
                    Message = ex.Message
                });
                return StatusCode(500, "Erro interno no servidor.");
            }
        }
        [HttpGet("ObterFuncionarios")]
        public async Task<IActionResult> ObterFuncionarios(int empresaId, int estabelecimentoId)
        {
            try
            {
                var funcionarios = await _unitOfWork.FuncionariosRepository.BuscarFuncionariosPorEmpresaEstabelecimento(empresaId, estabelecimentoId);
                if (funcionarios == null || !funcionarios.Any())
                    return NotFound(new { sucesso = false, message = "Nenhum funcionario encontrado para a empresa e estabelecimento informados." });
                { }

                return Ok(funcionarios.Select(x => new
                {
                    x.Id,
                    x.Usuarios?.Profiles?.FirstOrDefault()?.ClientesBlobs?.Blobs,
                    x.NomeFuncionario,
                    x.Celular,
                    x.Email,
                    x.Cargos?.Descricao,
                    x.Empresas?.RazaoSocial,
                    x.Estabelecimentos?.NomeFantasia

                }));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao listar os Funcionarios.");
                await _logsErrorRepository.Register(new LogsError
                {
                    DataLog = DateTime.Now,
                    Message = ex.Message
                });
                return StatusCode(500, "Erro interno no servidor.");
            }

            
        }
        [HttpPost("CadastrarServicoParaFuncionario")]
        [Authorize()]
        public async Task<IActionResult> CadastrarServicoParaFuncionario(FuncionarioServicosViewModel model)
        {
            try
            {
                var map = _mapper.Map<FuncionarioServicos>(model);
                await _unitOfWork.FuncionariosRepository.CadastrarServicoFuncionario(map);
                return Ok("Registro feito com sucesso.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao obter o Funcionarios por Id.");
                await _logsErrorRepository.Register(new LogsError
                {
                    DataLog = DateTime.Now,
                    Message = ex.Message
                });
                return StatusCode(500, "Erro interno no servidor.");
            }
        }

        [HttpGet("BuscarServicoParaFuncionario")]
        [Authorize()]
        public async Task<IActionResult> BuscarServicoParaFuncionario(int funcionarioId)
        {
            try
            {
               
                var resultado = await _unitOfWork.FuncionariosRepository.BuscarServicosPorFuncionario(funcionarioId);
                return Ok(resultado.Select(x => new
                {
                    x.Id,
                    x.Preco,
                    x.Duracao,
                    x.Servicos!.NomeServico
                }).ToList());
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao obter o Funcionarios por Id.");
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
