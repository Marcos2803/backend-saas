using fourfit.Core.Visitantes;
using fourfit.Core.Visitantes.Contracts;
using fourfit.Domain.Entities;
using fourfit.Domain.Intefaces;
using fourfit.WebApi.Academia.ViewModels.Visitantes;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace fourfit.WebApi.Academia.Controllers
{
    [Route("api/v1/[controller]")]
    [ApiController]
    [AllowAnonymous]
    public class VisitantesPublicosController : ControllerBase
    {
        private readonly ILogger<VisitantesPublicosController> _logger;
        private readonly IVisitanteApplicationService _visitanteApplicationService;
        private readonly ILogsErrorRepository _logsErrorRepository;

        public VisitantesPublicosController(
            ILogger<VisitantesPublicosController> logger,
            IVisitanteApplicationService visitanteApplicationService,
            ILogsErrorRepository logsErrorRepository)
        {
            _logger = logger;
            _visitanteApplicationService = visitanteApplicationService;
            _logsErrorRepository = logsErrorRepository;
        }

        [HttpGet("Formulario/{token}")]
        public async Task<IActionResult> ObterFormulario(string token)
        {
            try
            {
                var formulario = await _visitanteApplicationService.ObterFormularioPublicoAsync(token);

                if (formulario == null)
                    return NotFound(new { message = "O link publico informado nao esta disponivel." });

                return Ok(formulario);
            }
            catch (Exception ex)
            {
                await LogErroAsync(ex, "Erro ao carregar formulario publico de visitante.");
                return StatusCode(500, new { message = "Erro interno no servidor." });
            }
        }

        [HttpPost("Cadastrar/{token}")]
        public async Task<IActionResult> Cadastrar(
            string token,
            [FromBody] CadastrarVisitantePublicoViewModel model)
        {
            try
            {
                var visitante = await _visitanteApplicationService.CadastrarPublicoAsync(
                    token,
                    new CadastrarVisitantePublicoCommand
                    {
                        Nome = model?.Nome,
                        Telefone = model?.Telefone,
                        Email = model?.Email,
                        Observacao = model?.Observacao
                    });

                return Ok(new
                {
                    message = "Recebemos seu interesse. Nossa equipe vai continuar o atendimento por esta unidade.",
                    data = visitante
                });
            }
            catch (VisitanteDuplicidadeException)
            {
                return Conflict(new
                {
                    message = "Ja encontramos um cadastro relacionado com estes dados. Nossa equipe vai seguir a partir do registro existente."
                });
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
                await LogErroAsync(ex, "Erro ao cadastrar visitante por formulario publico.");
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
