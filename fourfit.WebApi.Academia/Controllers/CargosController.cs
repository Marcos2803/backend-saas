using AutoMapper;
using fourfit.Domain.Entities;
using fourfit.Domain.Intefaces;
using fourfit.WebApi.Academia.ViewModels.Cargos;
using Microsoft.AspNetCore.Mvc;

namespace fourfit.WebApi.Academia.Controllers
{
    [Route("api/v1/[controller]")]
    [ApiController]
    public class CargosController : ControllerBase
    {
        private readonly ILogger<CargosController> _logger;
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogsErrorRepository _logsErrorRepository;
        private readonly IMapper _mapper;

        public CargosController(
            ILogger<CargosController> logger,
            IUnitOfWork unitOfWork,
            ILogsErrorRepository logsErrorRepository,
            IMapper mapper)
        {
            _logger = logger;
            _unitOfWork = unitOfWork;
            _logsErrorRepository = logsErrorRepository;
            _mapper = mapper;
        }

        [HttpGet("ObterCargos")]
        public async Task<IActionResult> ObterCargos([FromQuery] string? search)
        {
            try
            {
                var cargos = await _unitOfWork.CargosRepository.BuscarTodosAsync(search);
                return Ok(cargos.Select(x => new
                {
                    x.Id,
                    x.Cargo,
                    x.Descricao
                }));
            }
            catch (Exception ex)
            {
                await LogErroAsync(ex, "Erro ao listar cargos.");
                return StatusCode(500, new { message = "Erro interno no servidor." });
            }
        }

        [HttpPost("Cadastrar")]
        public async Task<IActionResult> Cadastrar([FromBody] CargoViewModel model)
        {
            try
            {
                if (model == null || string.IsNullOrWhiteSpace(model.Cargo))
                    return BadRequest(new { message = "O nome do cargo é obrigatório." });

                if (await _unitOfWork.CargosRepository.ExisteCargoAsync(model.Cargo))
                    return Conflict(new { message = "Já existe um cargo com este nome." });

                var cargo = _mapper.Map<Cargos>(model);
                cargo.AtualizarDados(model.Cargo, model.Descricao);

                await _unitOfWork.CargosRepository.Cadastrar(cargo);

                return Ok(new
                {
                    message = "Cargo cadastrado com sucesso.",
                    data = new { cargo.Id, cargo.Cargo, cargo.Descricao }
                });
            }
            catch (Exception ex)
            {
                await LogErroAsync(ex, "Erro ao cadastrar cargo.");
                return StatusCode(500, new { message = "Erro interno no servidor." });
            }
        }

        [HttpPut("Atualizar/{id:int}")]
        public async Task<IActionResult> Atualizar(int id, [FromBody] CargoViewModel model)
        {
            try
            {
                if (id <= 0)
                    return BadRequest(new { message = "Id do cargo inválido." });

                if (model == null || string.IsNullOrWhiteSpace(model.Cargo))
                    return BadRequest(new { message = "O nome do cargo é obrigatório." });

                var cargo = await _unitOfWork.CargosRepository.BuscarPorIdAsync(id);
                if (cargo == null)
                    return NotFound(new { message = "Cargo não encontrado." });

                if (await _unitOfWork.CargosRepository.ExisteCargoAsync(model.Cargo, id))
                    return Conflict(new { message = "Já existe um cargo com este nome." });

                cargo.AtualizarDados(model.Cargo, model.Descricao);

                await _unitOfWork.CargosRepository.Atualizar(cargo);
                await _unitOfWork.CommitAsync();

                return Ok(new { message = "Cargo atualizado com sucesso." });
            }
            catch (Exception ex)
            {
                await LogErroAsync(ex, "Erro ao atualizar cargo.");
                return StatusCode(500, new { message = "Erro interno no servidor." });
            }
        }

        [HttpDelete("Excluir/{id:int}")]
        public async Task<IActionResult> Excluir(int id)
        {
            try
            {
                if (id <= 0)
                    return BadRequest(new { message = "Id do cargo inválido." });

                var cargo = await _unitOfWork.CargosRepository.BuscarPorIdAsync(id);
                if (cargo == null)
                    return NotFound(new { message = "Cargo não encontrado." });

                await _unitOfWork.CargosRepository.Excluir(id);

                return Ok(new { message = "Cargo excluído com sucesso." });
            }
            catch (Exception ex)
            {
                await LogErroAsync(ex, "Erro ao excluir cargo.");
                return StatusCode(500, new { message = "Erro interno no servidor." });
            }
        }

        private async Task LogErroAsync(Exception ex, string contexto)
        {
            _logger.LogError(ex, contexto);
            await _logsErrorRepository.Register(new LogsError
            {
                DataLog = DateTime.Now,
                Message = ex.Message
            });
        }
    }
}
