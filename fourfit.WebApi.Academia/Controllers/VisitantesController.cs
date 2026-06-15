using fourfit.Core.Auth.Exceptions;
using fourfit.Core.Auth.Operational;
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
    [Authorize]
    public class VisitantesController : ControllerBase
    {
        private readonly ILogger<VisitantesController> _logger;
        private readonly IVisitanteApplicationService _visitanteApplicationService;
        private readonly IOperationalContextService _operationalContextService;
        private readonly ILogsErrorRepository _logsErrorRepository;

        public VisitantesController(
            ILogger<VisitantesController> logger,
            IVisitanteApplicationService visitanteApplicationService,
            IOperationalContextService operationalContextService,
            ILogsErrorRepository logsErrorRepository)
        {
            _logger = logger;
            _visitanteApplicationService = visitanteApplicationService;
            _operationalContextService = operationalContextService;
            _logsErrorRepository = logsErrorRepository;
        }

        [HttpGet("ObterVisitantes")]
        public async Task<IActionResult> ObterVisitantes(
            [FromQuery] string? search,
            [FromQuery] string? status)
        {
            try
            {
                var operationalContext = await _operationalContextService.RequireScopeAsync("unit.visitors.read");
                var visitantes = await _visitanteApplicationService.ListarAsync(
                    new ListarVisitantesQuery
                    {
                        Search = search,
                        Status = status
                    },
                    operationalContext);

                return Ok(visitantes);
            }
            catch (AuthException ex)
            {
                return this.ToAuthError(ex);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                await LogErroAsync(ex, "Erro ao listar visitantes.");
                return StatusCode(500, new { message = "Erro interno no servidor." });
            }
        }

        [HttpGet("ObterPorId/{id:long}")]
        public async Task<IActionResult> ObterPorId(long id)
        {
            try
            {
                var operationalContext = await _operationalContextService.RequireScopeAsync("unit.visitors.read");
                var visitante = await _visitanteApplicationService.ObterPorIdAsync(id, operationalContext);

                if (visitante == null)
                    return NotFound(new { message = "Visitante nao encontrado." });

                return Ok(visitante);
            }
            catch (AuthException ex)
            {
                return this.ToAuthError(ex);
            }
            catch (Exception ex)
            {
                await LogErroAsync(ex, "Erro ao buscar visitante.");
                return StatusCode(500, new { message = "Erro interno no servidor." });
            }
        }

        [HttpPost("ValidarDuplicidade")]
        public async Task<IActionResult> ValidarDuplicidade(
            [FromBody] ValidarDuplicidadeVisitanteViewModel model)
        {
            try
            {
                var operationalContext = await _operationalContextService.RequireScopeAsync("unit.visitors.write");
                var resultado = await _visitanteApplicationService.ValidarDuplicidadeAsync(
                    new ValidarDuplicidadeVisitanteCommand
                    {
                        Telefone = model?.Telefone,
                        Email = model?.Email,
                        Documento = model?.Documento,
                        IgnoreVisitanteId = model?.IgnoreVisitanteId
                    },
                    operationalContext);

                return Ok(resultado);
            }
            catch (AuthException ex)
            {
                return this.ToAuthError(ex);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                await LogErroAsync(ex, "Erro ao validar duplicidade de visitante.");
                return StatusCode(500, new { message = "Erro interno no servidor." });
            }
        }

        [HttpPost("Cadastrar")]
        public async Task<IActionResult> Cadastrar([FromBody] CadastrarVisitanteViewModel model)
        {
            try
            {
                var operationalContext = await _operationalContextService.RequireScopeAsync("unit.visitors.write");
                var visitante = await _visitanteApplicationService.CadastrarInternoAsync(
                    new CadastrarVisitanteCommand
                    {
                        Nome = model?.Nome,
                        Telefone = model?.Telefone,
                        Email = model?.Email,
                        Documento = model?.Documento,
                        Origem = model?.Origem,
                        ResponsavelComercialId = model?.ResponsavelComercialId ?? 0,
                        Observacao = model?.Observacao
                    },
                    operationalContext);

                return Ok(new
                {
                    message = "Visitante cadastrado com sucesso.",
                    data = visitante
                });
            }
            catch (VisitanteDuplicidadeException ex)
            {
                return Conflict(new
                {
                    message = ex.Message,
                    data = ex.Resultado
                });
            }
            catch (AuthException ex)
            {
                return this.ToAuthError(ex);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                await LogErroAsync(ex, "Erro ao cadastrar visitante.");
                return StatusCode(500, new { message = "Erro interno no servidor." });
            }
        }

        [HttpPatch("AtualizarStatus/{id:long}")]
        public async Task<IActionResult> AtualizarStatus(
            long id,
            [FromBody] AtualizarVisitanteStatusViewModel model)
        {
            try
            {
                var operationalContext = await _operationalContextService.RequireScopeAsync("unit.visitors.write");
                var visitante = await _visitanteApplicationService.AtualizarStatusAsync(
                    id,
                    new AtualizarVisitanteStatusCommand
                    {
                        Status = model?.Status,
                        Observacao = model?.Observacao
                    },
                    operationalContext);

                return Ok(new
                {
                    message = "Status do visitante atualizado com sucesso.",
                    data = visitante
                });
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
                await LogErroAsync(ex, "Erro ao atualizar status do visitante.");
                return StatusCode(500, new { message = "Erro interno no servidor." });
            }
        }

        [HttpGet("LinkPublico")]
        public async Task<IActionResult> ObterLinkPublico()
        {
            try
            {
                var operationalContext = await _operationalContextService.RequireScopeAsync("unit.visitors.read");
                var link = await _visitanteApplicationService.ObterLinkPublicoAsync(operationalContext);

                if (link == null)
                    return NotFound(new { message = "Nenhum link publico configurado para a unidade ativa." });

                return Ok(link);
            }
            catch (AuthException ex)
            {
                return this.ToAuthError(ex);
            }
            catch (Exception ex)
            {
                await LogErroAsync(ex, "Erro ao obter link publico de visitantes.");
                return StatusCode(500, new { message = "Erro interno no servidor." });
            }
        }

        [HttpPost("LinkPublico")]
        public async Task<IActionResult> ConfigurarLinkPublico(
            [FromBody] ConfigurarLinkPublicoVisitanteViewModel model)
        {
            try
            {
                var operationalContext = await _operationalContextService.RequireScopeAsync("unit.visitors.write");
                var link = await _visitanteApplicationService.ConfigurarLinkPublicoAsync(
                    new ConfigurarLinkPublicoVisitanteCommand
                    {
                        OrigemPadrao = model?.OrigemPadrao,
                        ResponsavelComercialId = model?.ResponsavelComercialId ?? 0,
                        RegenerarToken = model?.RegenerarToken ?? false
                    },
                    operationalContext);

                return Ok(new
                {
                    message = "Link publico do visitante configurado com sucesso.",
                    data = link
                });
            }
            catch (AuthException ex)
            {
                return this.ToAuthError(ex);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                await LogErroAsync(ex, "Erro ao configurar link publico de visitantes.");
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
