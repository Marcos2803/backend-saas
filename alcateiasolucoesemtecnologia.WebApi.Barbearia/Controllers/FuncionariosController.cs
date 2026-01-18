using alcateiasolucoesemtecnologia.Domain.Entities;
using alcateiasolucoesemtecnologia.Domain.Intefaces;
using alcateiasolucoesemtecnologia.WebApi.Barbearia.ViewModels.Funcionarios;
using AutoMapper;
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

        [HttpGet("FuncionariosAtivos")]
        public async Task<IActionResult> BuscarFuncionarios()
        {
            try
            {
                var funcionarios = await _unitOfWork.FuncionariosRepository
                    .BuscarFuncionarios();

                return Ok(funcionarios);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao buscar funcionários ativos.");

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
