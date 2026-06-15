using AutoMapper;
using fourfit.Core.Auth.Contracts;
using fourfit.Core.Auth.Exceptions;
using fourfit.Core.Auth.Operational;
using fourfit.Core.Partners;
using fourfit.Core.Partners.Contracts;
using fourfit.Core.TurmasAula;
using fourfit.Domain.Entities;
using fourfit.Domain.Intefaces;
using fourfit.WebApi.Academia.ViewModels.TurmasAula;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace fourfit.WebApi.Academia.Controllers
{
    [Route("api/v1/[controller]")]
    [ApiController]
    [Authorize]
    public class TurmasAulaController : ControllerBase
    {
        private readonly ILogger<TurmasAulaController> _logger;
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogsErrorRepository _logsErrorRepository;
        private readonly IMapper _mapper;
        private readonly IOperationalContextService _operationalContextService;
        private readonly IAlunoAgendaApplicationService _alunoAgendaApplicationService;
        private readonly IPartnerClassSyncService _partnerClassSyncService;

        public TurmasAulaController(
            ILogger<TurmasAulaController> logger,
            IUnitOfWork unitOfWork,
            ILogsErrorRepository logsErrorRepository,
            IMapper mapper,
            IOperationalContextService operationalContextService,
            IAlunoAgendaApplicationService alunoAgendaApplicationService,
            IPartnerClassSyncService partnerClassSyncService)
        {
            _logger = logger;
            _unitOfWork = unitOfWork;
            _logsErrorRepository = logsErrorRepository;
            _mapper = mapper;
            _operationalContextService = operationalContextService;
            _alunoAgendaApplicationService = alunoAgendaApplicationService;
            _partnerClassSyncService = partnerClassSyncService;
        }

        [HttpGet("ObterTurmas")]
        public async Task<IActionResult> ObterTurmas(
            [FromQuery] string? search,
            [FromQuery] int? estabelecimentoId,
            [FromQuery] DateTime? dataAula)
        {
            try
            {
                var operationalContext = await _operationalContextService.RequireScopeAsync(
                    "unit.turmas.read",
                    estabelecimentoId: estabelecimentoId);

                var turmas = await _unitOfWork.TurmaAulaRepository.BuscarTodosAsync(
                    search,
                    operationalContext.ActiveEstabelecimentoId,
                    dataAula);

                return Ok(turmas.Select(x => new
                {
                    x.Id,
                    x.EstabelecimentoId,
                    estabelecimentoNomeFantasia = x.Estabelecimento!.NomeFantasia,
                    x.ModalidadeId,
                    modalidadeDescricao = x.Modalidade!.Descricao,
                    x.FuncionarioId,
                    coachNome = x.Funcionario!.NomeFuncionario,
                    x.Titulo,
                    x.Descricao,
                    x.DataAula,
                    x.HoraInicio,
                    x.HoraFim,
                    x.CapacidadeMaxima,
                    x.PermiteListaEspera,
                    x.Ativa
                }));
            }
            catch (AuthException ex)
            {
                return this.ToAuthError(ex);
            }
            catch (Exception ex)
            {
                await LogErroAsync(ex, "Erro ao listar turmas de aula.");
                return StatusCode(500, new { message = "Erro interno no servidor." });
            }
        }

        [HttpGet("AlunoAgenda")]
        public async Task<IActionResult> AlunoAgenda([FromQuery] DateTime? dataAula, CancellationToken cancellationToken)
        {
            try
            {
                var turmas = await _alunoAgendaApplicationService.ListarAsync(dataAula, cancellationToken);
                return Ok(turmas);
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
                await LogErroAsync(ex, "Erro ao listar agenda do aluno.");
                return StatusCode(500, new { message = "Erro interno no servidor." });
            }
        }

        [HttpGet("AlunoDetalhe/{id:long}")]
        public async Task<IActionResult> AlunoDetalhe(
            long id,
            [FromServices] IAlunoOperacoesApplicationService alunoOperacoesApplicationService,
            CancellationToken cancellationToken)
        {
            try
            {
                var detalhe = await alunoOperacoesApplicationService.ObterDetalheTurmaAsync(id, cancellationToken);
                return Ok(detalhe);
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
                await LogErroAsync(ex, "Erro ao obter detalhe da aula para o aluno.");
                return StatusCode(500, new { message = "Erro interno no servidor." });
            }
        }

        [HttpPost("Cadastrar")]
        public async Task<IActionResult> Cadastrar([FromBody] TurmaAulaViewModel model)
        {
            try
            {
                if (model == null)
                    return BadRequest(new { message = "Dados da turma sao obrigatorios." });

                var operationalContext = await _operationalContextService.RequireScopeAsync(
                    "unit.turmas.write",
                    estabelecimentoId: model.EstabelecimentoId);

                model.EstabelecimentoId = operationalContext.ActiveEstabelecimentoId;

                var validationMessage = await ValidarTurmaAsync(model);
                if (validationMessage != null)
                    return BadRequest(new { message = validationMessage });

                var turma = _mapper.Map<TurmaAula>(model);
                turma.AtualizarDados(
                    operationalContext.ActiveEstabelecimentoId,
                    model.ModalidadeId,
                    model.FuncionarioId,
                    model.Titulo,
                    model.Descricao,
                    model.DataAula,
                    model.HoraInicio,
                    model.HoraFim,
                    model.CapacidadeMaxima,
                    model.PermiteListaEspera,
                    model.Ativa);

                await _unitOfWork.TurmaAulaRepository.Cadastrar(turma);
                var partnerSync = await TrySyncPartnersAsync(
                    operationalContext.ActiveEstabelecimentoId,
                    turma.Id);

                return Ok(new
                {
                    message = "Turma cadastrada com sucesso.",
                    data = new
                    {
                        turma.Id,
                        partnerSync
                    }
                });
            }
            catch (AuthException ex)
            {
                return this.ToAuthError(ex);
            }
            catch (Exception ex)
            {
                await LogErroAsync(ex, "Erro ao cadastrar turma de aula.");
                return StatusCode(500, new { message = "Erro interno no servidor." });
            }
        }

        [HttpPut("Atualizar/{id:long}")]
        public async Task<IActionResult> Atualizar(long id, [FromBody] TurmaAulaViewModel model)
        {
            try
            {
                if (model == null)
                    return BadRequest(new { message = "Dados da turma sao obrigatorios." });

                var operationalContext = await _operationalContextService.RequireScopeAsync(
                    "unit.turmas.write",
                    estabelecimentoId: model.EstabelecimentoId);

                if (id <= 0)
                    return BadRequest(new { message = "Id da turma invalido." });

                var turma = await _unitOfWork.TurmaAulaRepository.BuscarPorIdAsync(id);
                if (turma == null)
                    return NotFound(new { message = "Turma nao encontrada." });

                EnsureTurmaNoContextoAtivo(turma, operationalContext);

                model.EstabelecimentoId = operationalContext.ActiveEstabelecimentoId;

                var validationMessage = await ValidarTurmaAsync(model, id);
                if (validationMessage != null)
                    return BadRequest(new { message = validationMessage });

                turma.AtualizarDados(
                    operationalContext.ActiveEstabelecimentoId,
                    model.ModalidadeId,
                    model.FuncionarioId,
                    model.Titulo,
                    model.Descricao,
                    model.DataAula,
                    model.HoraInicio,
                    model.HoraFim,
                    model.CapacidadeMaxima,
                    model.PermiteListaEspera,
                    model.Ativa);

                await _unitOfWork.TurmaAulaRepository.Atualizar(turma);
                await _unitOfWork.CommitAsync();
                var partnerSync = await TrySyncPartnersAsync(
                    operationalContext.ActiveEstabelecimentoId,
                    turma.Id);

                return Ok(new
                {
                    message = "Turma atualizada com sucesso.",
                    data = new
                    {
                        turma.Id,
                        partnerSync
                    }
                });
            }
            catch (AuthException ex)
            {
                return this.ToAuthError(ex);
            }
            catch (Exception ex)
            {
                await LogErroAsync(ex, "Erro ao atualizar turma de aula.");
                return StatusCode(500, new { message = "Erro interno no servidor." });
            }
        }

        [HttpDelete("Excluir/{id:long}")]
        public async Task<IActionResult> Excluir(long id)
        {
            try
            {
                var operationalContext = await _operationalContextService.RequireScopeAsync("unit.turmas.write");

                if (id <= 0)
                    return BadRequest(new { message = "Id da turma invalido." });

                var turma = await _unitOfWork.TurmaAulaRepository.BuscarPorIdAsync(id);
                if (turma == null)
                    return NotFound(new { message = "Turma nao encontrada." });

                EnsureTurmaNoContextoAtivo(turma, operationalContext);

                await _unitOfWork.TurmaAulaRepository.Excluir(id);

                return Ok(new { message = "Turma excluida com sucesso." });
            }
            catch (AuthException ex)
            {
                return this.ToAuthError(ex);
            }
            catch (Exception ex)
            {
                await LogErroAsync(ex, "Erro ao excluir turma de aula.");
                return StatusCode(500, new { message = "Erro interno no servidor." });
            }
        }

        private async Task<string?> ValidarTurmaAsync(
            TurmaAulaViewModel model,
            long? ignoreId = null)
        {
            if (model == null)
                return "Dados da turma sao obrigatorios.";

            if (string.IsNullOrWhiteSpace(model.Titulo))
                return "O titulo da turma e obrigatorio.";

            if (model.EstabelecimentoId <= 0 || model.ModalidadeId <= 0 || model.FuncionarioId <= 0)
                return "Estabelecimento, modalidade e coach sao obrigatorios.";

            if (model.CapacidadeMaxima <= 0)
                return "A capacidade maxima deve ser maior que zero.";

            if (model.HoraFim <= model.HoraInicio)
                return "O horario final deve ser maior que o horario inicial.";

            var estabelecimento = await _unitOfWork.EstabelecimentosRepository.BuscarPorId(model.EstabelecimentoId);
            if (estabelecimento == null)
                return "Estabelecimento nao encontrado.";

            var modalidade = await _unitOfWork.ModalidadesRepository.BuscarPorIdAsync(model.ModalidadeId);
            if (modalidade == null)
                return "Modalidade nao encontrada.";

            var funcionario = await _unitOfWork.FuncionariosRepository.BuscarPorIdAsync(model.FuncionarioId);
            if (funcionario == null || funcionario.EstabelecimentoId != model.EstabelecimentoId)
                return "Coach nao encontrado para esta unidade.";

            var existeConflito = await _unitOfWork.TurmaAulaRepository.ExisteConflitoAsync(
                model.EstabelecimentoId,
                model.FuncionarioId,
                model.DataAula,
                model.HoraInicio,
                model.HoraFim,
                ignoreId);

            if (existeConflito)
                return "Ja existe uma turma conflitante para este coach nesse horario.";

            return null;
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

        private async Task<IReadOnlyCollection<object>> TrySyncPartnersAsync(
            int estabelecimentoId,
            long turmaId)
        {
            var configs =
                await _unitOfWork.PartnerIntegrationConfigRepository.BuscarAtivasParaSincronizacaoAsync(
                    estabelecimentoId);

            var syncResults = new List<object>();
            foreach (var config in configs
                .GroupBy(x => x.Provider)
                .Select(x => x.First()))
            {
                try
                {
                    var result = await _partnerClassSyncService.SyncTurmaAsync(turmaId, config.Provider);
                    syncResults.Add(result);
                }
                catch (Exception ex)
                {
                    _logger.LogWarning(
                        ex,
                        "Falha ao sincronizar a turma {TurmaId} com o provider {Provider}.",
                        turmaId,
                        config.Provider);

                    syncResults.Add(new PartnerClassPublishResultDto
                    {
                        Provider = config.Provider,
                        Success = false,
                        ExternalStatus = "failed",
                        Message = ex.Message
                    });
                }
            }

            return syncResults;
        }

        private static void EnsureTurmaNoContextoAtivo(
            TurmaAula turma,
            OperationalContextSnapshotDto operationalContext)
        {
            if (turma.EstabelecimentoId != operationalContext.ActiveEstabelecimentoId)
            {
                throw new AuthException(
                    AuthErrorCodes.NoContext,
                    "A turma informada nao pertence a unidade ativa da sessao.");
            }
        }
    }
}
