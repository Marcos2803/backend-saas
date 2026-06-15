using fourfit.Core.Auth.Exceptions;
using fourfit.Core.FeedInstitucional;
using fourfit.Core.FeedInstitucional.Contracts;
using fourfit.Domain.Entities;
using fourfit.Domain.Intefaces;
using fourfit.WebApi.Academia.ViewModels.FeedInstitucional;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace fourfit.WebApi.Academia.Controllers
{
    [Route("api/v1/[controller]")]
    [ApiController]
    [Authorize]
    public class FeedInstitucionalController : ControllerBase
    {
        private readonly ILogger<FeedInstitucionalController> _logger;
        private readonly IFeedInstitucionalApplicationService _feedInstitucionalApplicationService;
        private readonly ILogsErrorRepository _logsErrorRepository;

        public FeedInstitucionalController(
            ILogger<FeedInstitucionalController> logger,
            IFeedInstitucionalApplicationService feedInstitucionalApplicationService,
            ILogsErrorRepository logsErrorRepository)
        {
            _logger = logger;
            _feedInstitucionalApplicationService = feedInstitucionalApplicationService;
            _logsErrorRepository = logsErrorRepository;
        }

        [HttpGet("AlunoHome")]
        public async Task<IActionResult> AlunoHome([FromQuery] int limit = 20, CancellationToken cancellationToken = default)
        {
            try
            {
                var items = await _feedInstitucionalApplicationService.ListarParaAlunoAsync(limit, cancellationToken);
                return Ok(items);
            }
            catch (AuthException ex)
            {
                return this.ToAuthError(ex);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                await LogErroAsync(ex, "Erro ao listar feed institucional.");
                return StatusCode(500, new { message = "Erro interno no servidor." });
            }
        }

        [HttpGet("MeuFeed")]
        public async Task<IActionResult> MeuFeed([FromQuery] int limit = 20, CancellationToken cancellationToken = default)
        {
            try
            {
                var items = await _feedInstitucionalApplicationService.ListarMeuFeedAlunoAsync(limit, cancellationToken);
                return Ok(items);
            }
            catch (AuthException ex)
            {
                return this.ToAuthError(ex);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                await LogErroAsync(ex, "Erro ao listar meu feed.");
                return StatusCode(500, new { message = "Erro interno no servidor." });
            }
        }

        [HttpPost("MeuFeed/Publicar")]
        public async Task<IActionResult> PublicarMeuFeed(
            [FromBody] PublicarMeuFeedAlunoViewModel model,
            CancellationToken cancellationToken = default)
        {
            try
            {
                if (model == null)
                {
                    return BadRequest(new { message = "Dados da publicacao sao obrigatorios." });
                }

                var item = await _feedInstitucionalApplicationService.PublicarComoAlunoAsync(
                    new PublicarMeuFeedAlunoCommand
                    {
                        Conteudo = model.Conteudo,
                        ImagemUrl = model.ImagemUrl
                    },
                    cancellationToken);

                return Ok(new
                {
                    message = "Post publicado com sucesso.",
                    data = item
                });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (AuthException ex)
            {
                return this.ToAuthError(ex);
            }
            catch (Exception ex)
            {
                await LogErroAsync(ex, "Erro ao publicar item do meu feed.");
                return StatusCode(500, new { message = "Erro interno no servidor." });
            }
        }

        [HttpPost("Publicar")]
        public async Task<IActionResult> Publicar([FromBody] PublicarFeedInstitucionalViewModel model, CancellationToken cancellationToken = default)
        {
            try
            {
                if (model == null)
                {
                    return BadRequest(new { message = "Dados da publicacao sao obrigatorios." });
                }

                var item = await _feedInstitucionalApplicationService.PublicarAsync(
                    new PublicarFeedInstitucionalCommand
                    {
                        Categoria = model.Categoria,
                        Titulo = model.Titulo,
                        Conteudo = model.Conteudo,
                        ImagemUrl = model.ImagemUrl
                    },
                    cancellationToken);

                return Ok(new
                {
                    message = "Publicacao institucional criada com sucesso.",
                    data = item
                });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (AuthException ex)
            {
                return this.ToAuthError(ex);
            }
            catch (Exception ex)
            {
                await LogErroAsync(ex, "Erro ao publicar item institucional.");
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
