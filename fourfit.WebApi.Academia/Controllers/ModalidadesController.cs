using AutoMapper;
using fourfit.Domain.Entities;
using fourfit.Domain.Intefaces;
using fourfit.WebApi.Academia.ViewModels.Modalidades;
using Microsoft.AspNetCore.Mvc;

namespace fourfit.WebApi.Academia.Controllers
{
    [Route("api/v1/[controller]")]
    [ApiController]
    public class ModalidadesController : ControllerBase
    {
        private readonly ILogger<ModalidadesController> _logger;
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogsErrorRepository _logsErrorRepository;
        private readonly IMapper _mapper;

        public ModalidadesController(
            ILogger<ModalidadesController> logger,
            IUnitOfWork unitOfWork,
            ILogsErrorRepository logsErrorRepository,
            IMapper mapper)
        {
            _logger = logger;
            _unitOfWork = unitOfWork;
            _logsErrorRepository = logsErrorRepository;
            _mapper = mapper;
        }

        [HttpGet("ObterModalidades")]
        public async Task<IActionResult> ObterModalidades([FromQuery] string? search)
        {
            try
            {
                var modalidades = await _unitOfWork.ModalidadesRepository.BuscarTodosAsync(search);
                return Ok(modalidades.Select(x => new
                {
                    x.Id,
                    x.Descricao,
                    x.PermiteCheckin,
                    x.Status
                }));
            }
            catch (Exception ex)
            {
                await LogErroAsync(ex, "Erro ao listar modalidades.");
                return StatusCode(500, new { message = "Erro interno no servidor." });
            }
        }

        [HttpPost("Cadastrar")]
        public async Task<IActionResult> Cadastrar([FromBody] ModalidadeViewModel model)
        {
            try
            {
                if (model == null || string.IsNullOrWhiteSpace(model.Descricao))
                    return BadRequest(new { message = "A descricao da modalidade e obrigatoria." });

                if (await _unitOfWork.ModalidadesRepository.ExisteDescricaoAsync(model.Descricao))
                    return Conflict(new { message = "Ja existe uma modalidade com esta descricao." });

                var modalidade = _mapper.Map<Modalidades>(model);
                modalidade.AtualizarDados(
                    model.Descricao,
                    model.PermiteCheckin,
                    string.IsNullOrWhiteSpace(model.Status) ? "Ativo" : model.Status);

                await _unitOfWork.ModalidadesRepository.Cadastrar(modalidade);

                return Ok(new
                {
                    message = "Modalidade cadastrada com sucesso.",
                    data = new
                    {
                        modalidade.Id,
                        modalidade.Descricao,
                        modalidade.PermiteCheckin,
                        modalidade.Status
                    }
                });
            }
            catch (Exception ex)
            {
                await LogErroAsync(ex, "Erro ao cadastrar modalidade.");
                return StatusCode(500, new { message = "Erro interno no servidor." });
            }
        }

        [HttpPut("Atualizar/{id:long}")]
        public async Task<IActionResult> Atualizar(long id, [FromBody] ModalidadeViewModel model)
        {
            try
            {
                if (id <= 0)
                    return BadRequest(new { message = "Id da modalidade invalido." });

                if (model == null || string.IsNullOrWhiteSpace(model.Descricao))
                    return BadRequest(new { message = "A descricao da modalidade e obrigatoria." });

                var modalidade = await _unitOfWork.ModalidadesRepository.BuscarPorIdAsync(id);
                if (modalidade == null)
                    return NotFound(new { message = "Modalidade nao encontrada." });

                if (await _unitOfWork.ModalidadesRepository.ExisteDescricaoAsync(model.Descricao, id))
                    return Conflict(new { message = "Ja existe uma modalidade com esta descricao." });

                modalidade.AtualizarDados(
                    model.Descricao,
                    model.PermiteCheckin,
                    string.IsNullOrWhiteSpace(model.Status) ? modalidade.Status : model.Status);

                await _unitOfWork.ModalidadesRepository.Atualizar(modalidade);
                await _unitOfWork.CommitAsync();

                return Ok(new { message = "Modalidade atualizada com sucesso." });
            }
            catch (Exception ex)
            {
                await LogErroAsync(ex, "Erro ao atualizar modalidade.");
                return StatusCode(500, new { message = "Erro interno no servidor." });
            }
        }

        [HttpDelete("Excluir/{id:long}")]
        public async Task<IActionResult> Excluir(long id)
        {
            try
            {
                if (id <= 0)
                    return BadRequest(new { message = "Id da modalidade invalido." });

                var modalidade = await _unitOfWork.ModalidadesRepository.BuscarPorIdAsync(id);
                if (modalidade == null)
                    return NotFound(new { message = "Modalidade nao encontrada." });

                await _unitOfWork.ModalidadesRepository.Excluir(id);

                return Ok(new { message = "Modalidade excluida com sucesso." });
            }
            catch (Exception ex)
            {
                await LogErroAsync(ex, "Erro ao excluir modalidade.");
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
