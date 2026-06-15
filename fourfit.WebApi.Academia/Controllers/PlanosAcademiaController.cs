using fourfit.Core.Auth.Exceptions;
using fourfit.Core.Auth.Operational;
using fourfit.Domain.Auth.Session;
using fourfit.Domain.Entities;
using fourfit.Domain.Entities.Generics;
using fourfit.Domain.Intefaces;
using fourfit.WebApi.Academia.ViewModels.Planos;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace fourfit.WebApi.Academia.Controllers
{
    [Route("api/v1/[controller]")]
    [ApiController]
    [Authorize]
    public class PlanosAcademiaController : ControllerBase
    {
        private readonly ILogger<PlanosAcademiaController> _logger;
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogsErrorRepository _logsErrorRepository;
        private readonly IOperationalContextService _operationalContextService;
        private readonly ICurrentSessionContextAccessor _currentSessionContextAccessor;

        public PlanosAcademiaController(
            ILogger<PlanosAcademiaController> logger,
            IUnitOfWork unitOfWork,
            ILogsErrorRepository logsErrorRepository,
            IOperationalContextService operationalContextService,
            ICurrentSessionContextAccessor currentSessionContextAccessor)
        {
            _logger = logger;
            _unitOfWork = unitOfWork;
            _logsErrorRepository = logsErrorRepository;
            _operationalContextService = operationalContextService;
            _currentSessionContextAccessor = currentSessionContextAccessor;
        }

        [HttpGet("ObterPlanos")]
        public async Task<IActionResult> ObterPlanos(
            [FromQuery] string? search,
            [FromQuery] bool onlyActive = false)
        {
            try
            {
                if (!CanViewAdministrativeCatalog())
                {
                    onlyActive = true;
                }

                var planos = await _unitOfWork.PlanosAcademiaRepository.BuscarTodosAsync(search);
                if (onlyActive)
                {
                    planos = planos.Where(x => x.Ativo);
                }

                return Ok(planos.Select(MapPlano));
            }
            catch (Exception ex)
            {
                await LogErroAsync(ex, "Erro ao listar planos da academia.");
                return StatusCode(500, new { message = "Erro interno no servidor." });
            }
        }

        [HttpPost("Cadastrar")]
        public async Task<IActionResult> Cadastrar([FromBody] PlanoAcademiaViewModel model)
        {
            try
            {
                await _operationalContextService.RequireScopeAsync("unit.plans.write");

                var validacao = await ValidarPlanoAsync(model);
                if (validacao != null)
                    return BadRequest(new { message = validacao });

                var plano = new PlanosAcademia();
                plano.AtualizarDados(
                    model.Nome,
                    model.Descricao,
                    model.ValorBase,
                    model.DuracaoMeses,
                    model.LimiteAulasSemana,
                    model.AcessoLivre,
                    model.Ativo);

                var id = await _unitOfWork.BaseRepository<PlanosAcademia>().CadastrarComRetorno(plano);

                return Ok(new { message = "Plano cadastrado com sucesso.", data = new { id } });
            }
            catch (AuthException ex)
            {
                return this.ToAuthError(ex);
            }
            catch (Exception ex)
            {
                await LogErroAsync(ex, "Erro ao cadastrar plano da academia.");
                return StatusCode(500, new { message = "Erro interno no servidor." });
            }
        }

        [HttpPut("Atualizar/{id:long}")]
        public async Task<IActionResult> Atualizar(long id, [FromBody] PlanoAcademiaViewModel model)
        {
            try
            {
                await _operationalContextService.RequireScopeAsync("unit.plans.write");

                if (id <= 0)
                    return BadRequest(new { message = "Id do plano invalido." });

                var plano = await _unitOfWork.PlanosAcademiaRepository.BuscarPorIdAsync(id);
                if (plano == null)
                    return NotFound(new { message = "Plano nao encontrado." });

                var validacao = await ValidarPlanoAsync(model, id);
                if (validacao != null)
                    return BadRequest(new { message = validacao });

                plano.AtualizarDados(
                    model.Nome,
                    model.Descricao,
                    model.ValorBase,
                    model.DuracaoMeses,
                    model.LimiteAulasSemana,
                    model.AcessoLivre,
                    model.Ativo);

                await _unitOfWork.BaseRepository<PlanosAcademia>().Atualizar(plano);
                await _unitOfWork.CommitAsync();

                return Ok(new { message = "Plano atualizado com sucesso." });
            }
            catch (AuthException ex)
            {
                return this.ToAuthError(ex);
            }
            catch (Exception ex)
            {
                await LogErroAsync(ex, "Erro ao atualizar plano da academia.");
                return StatusCode(500, new { message = "Erro interno no servidor." });
            }
        }

        [HttpDelete("Excluir/{id:long}")]
        public async Task<IActionResult> Excluir(long id)
        {
            try
            {
                await _operationalContextService.RequireScopeAsync("unit.plans.write");

                if (id <= 0)
                    return BadRequest(new { message = "Id do plano invalido." });

                var plano = await _unitOfWork.PlanosAcademiaRepository.BuscarPorIdAsync(id);
                if (plano == null)
                    return NotFound(new { message = "Plano nao encontrado." });

                if (await _unitOfWork.PlanosAcademiaRepository.PossuiVinculosAsync(id))
                    return Conflict(new { message = "O plano possui alunos vinculados e nao pode ser excluido." });

                await _unitOfWork.BaseRepository<PlanosAcademia>().Excluir(id);
                return Ok(new { message = "Plano excluido com sucesso." });
            }
            catch (AuthException ex)
            {
                return this.ToAuthError(ex);
            }
            catch (Exception ex)
            {
                await LogErroAsync(ex, "Erro ao excluir plano da academia.");
                return StatusCode(500, new { message = "Erro interno no servidor." });
            }
        }

        private async Task<string?> ValidarPlanoAsync(PlanoAcademiaViewModel model, long? ignoreId = null)
        {
            if (model == null)
                return "Dados do plano sao obrigatorios.";

            if (string.IsNullOrWhiteSpace(model.Nome) ||
                string.IsNullOrWhiteSpace(model.Descricao) ||
                model.ValorBase <= 0 ||
                model.DuracaoMeses <= 0 ||
                model.LimiteAulasSemana < 0)
            {
                return "Preencha os dados obrigatorios do plano.";
            }

            if (await _unitOfWork.PlanosAcademiaRepository.ExisteNomeAsync(model.Nome, ignoreId))
                return "Ja existe um plano com este nome.";

            return null;
        }

        private static object MapPlano(PlanosAcademia plano) => new
        {
            plano.Id,
            plano.Nome,
            plano.Descricao,
            plano.ValorBase,
            plano.DuracaoMeses,
            plano.LimiteAulasSemana,
            plano.AcessoLivre,
            plano.Ativo
        };

        private bool CanViewAdministrativeCatalog()
        {
            var currentSession = _currentSessionContextAccessor.GetCurrent();
            if (!currentSession.IsAuthenticated)
                return false;

            if (currentSession.HasRole("ADMIN_SISTEMA") ||
                currentSession.HasRole("ADMINISTRADOR_EMPRESA") ||
                currentSession.HasRole("ADMINISTRADOR_ACADEMIA") ||
                currentSession.HasRole("ADMIN_EMPRESA") ||
                currentSession.HasRole("GERENTE") ||
                currentSession.HasRole("FUNCIONARIO"))
            {
                return true;
            }

            return HasScope(currentSession.Scopes, "unit.plans.read") ||
                HasScope(currentSession.Scopes, "unit.plans.write");
        }

        private static bool HasScope(IEnumerable<string> scopes, string expectedScope)
        {
            return scopes.Any(scope =>
                string.Equals(scope, expectedScope, StringComparison.OrdinalIgnoreCase));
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
