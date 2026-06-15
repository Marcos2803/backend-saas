using AutoMapper;
using fourfit.Core.Auth.Contracts;
using fourfit.Core.Auth.Exceptions;
using fourfit.Core.Auth.Operational;
using fourfit.Domain.Entities;
using fourfit.Domain.Intefaces;
using fourfit.WebApi.Academia.ViewModels.GradeHorarios;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace fourfit.WebApi.Academia.Controllers
{
    [Route("api/v1/[controller]")]
    [ApiController]
    [Authorize]
    public class GradeHorarioItensController : ControllerBase
    {
        private readonly ILogger<GradeHorarioItensController> _logger;
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogsErrorRepository _logsErrorRepository;
        private readonly IMapper _mapper;
        private readonly IOperationalContextService _operationalContextService;

        public GradeHorarioItensController(
            ILogger<GradeHorarioItensController> logger,
            IUnitOfWork unitOfWork,
            ILogsErrorRepository logsErrorRepository,
            IMapper mapper,
            IOperationalContextService operationalContextService)
        {
            _logger = logger;
            _unitOfWork = unitOfWork;
            _logsErrorRepository = logsErrorRepository;
            _mapper = mapper;
            _operationalContextService = operationalContextService;
        }

        [HttpGet("ObterItens")]
        public async Task<IActionResult> ObterItens(
            [FromQuery] string? search,
            [FromQuery] int? estabelecimentoId)
        {
            try
            {
                var operationalContext = await _operationalContextService.RequireScopeAsync(
                    "unit.turmas.read",
                    estabelecimentoId: estabelecimentoId);

                var itens = await _unitOfWork.GradeHorarioItemRepository.BuscarTodosAsync(
                    search,
                    operationalContext.ActiveEstabelecimentoId);

                return Ok(itens.Select(x => new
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
                    x.DiaSemana,
                    x.HoraInicio,
                    x.HoraFim,
                    x.DataInicioVigencia,
                    x.DataFimVigencia,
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
                await LogErroAsync(ex, "Erro ao listar itens da grade.");
                return StatusCode(500, new { message = "Erro interno no servidor." });
            }
        }

        [HttpPost("Cadastrar")]
        public async Task<IActionResult> Cadastrar([FromBody] GradeHorarioItemViewModel model)
        {
            try
            {
                if (model == null)
                    return BadRequest(new { message = "Dados do item sao obrigatorios." });

                var operationalContext = await _operationalContextService.RequireScopeAsync(
                    "unit.turmas.write",
                    estabelecimentoId: model.EstabelecimentoId);

                model.EstabelecimentoId = operationalContext.ActiveEstabelecimentoId;

                var validationMessage = await ValidarItemAsync(model);
                if (validationMessage != null)
                    return BadRequest(new { message = validationMessage });

                var item = _mapper.Map<GradeHorarioItem>(model);
                item.AtualizarDados(
                    model.EstabelecimentoId,
                    model.ModalidadeId,
                    model.FuncionarioId,
                    model.Titulo,
                    model.Descricao,
                    model.DiaSemana,
                    model.HoraInicio,
                    model.HoraFim,
                    model.DataInicioVigencia,
                    model.DataFimVigencia,
                    model.CapacidadeMaxima,
                    model.PermiteListaEspera,
                    model.Ativa);

                await _unitOfWork.GradeHorarioItemRepository.Cadastrar(item);

                return Ok(new
                {
                    message = "Item da grade cadastrado com sucesso.",
                    data = new { item.Id }
                });
            }
            catch (AuthException ex)
            {
                return this.ToAuthError(ex);
            }
            catch (Exception ex)
            {
                await LogErroAsync(ex, "Erro ao cadastrar item da grade.");
                return StatusCode(500, new { message = "Erro interno no servidor." });
            }
        }

        [HttpPut("Atualizar/{id:long}")]
        public async Task<IActionResult> Atualizar(long id, [FromBody] GradeHorarioItemViewModel model)
        {
            try
            {
                if (model == null)
                    return BadRequest(new { message = "Dados do item sao obrigatorios." });

                var operationalContext = await _operationalContextService.RequireScopeAsync(
                    "unit.turmas.write",
                    estabelecimentoId: model.EstabelecimentoId);

                if (id <= 0)
                    return BadRequest(new { message = "Id do item invalido." });

                var item = await _unitOfWork.GradeHorarioItemRepository.BuscarPorIdAsync(id);
                if (item == null)
                    return NotFound(new { message = "Item da grade nao encontrado." });

                EnsureItemNoContextoAtivo(item, operationalContext);
                model.EstabelecimentoId = operationalContext.ActiveEstabelecimentoId;

                var validationMessage = await ValidarItemAsync(model, id);
                if (validationMessage != null)
                    return BadRequest(new { message = validationMessage });

                item.AtualizarDados(
                    model.EstabelecimentoId,
                    model.ModalidadeId,
                    model.FuncionarioId,
                    model.Titulo,
                    model.Descricao,
                    model.DiaSemana,
                    model.HoraInicio,
                    model.HoraFim,
                    model.DataInicioVigencia,
                    model.DataFimVigencia,
                    model.CapacidadeMaxima,
                    model.PermiteListaEspera,
                    model.Ativa);

                await _unitOfWork.GradeHorarioItemRepository.Atualizar(item);
                await _unitOfWork.CommitAsync();

                return Ok(new { message = "Item da grade atualizado com sucesso." });
            }
            catch (AuthException ex)
            {
                return this.ToAuthError(ex);
            }
            catch (Exception ex)
            {
                await LogErroAsync(ex, "Erro ao atualizar item da grade.");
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
                    return BadRequest(new { message = "Id do item invalido." });

                var item = await _unitOfWork.GradeHorarioItemRepository.BuscarPorIdAsync(id);
                if (item == null)
                    return NotFound(new { message = "Item da grade nao encontrado." });

                EnsureItemNoContextoAtivo(item, operationalContext);

                await _unitOfWork.GradeHorarioItemRepository.Excluir(id);

                return Ok(new { message = "Item da grade excluido com sucesso." });
            }
            catch (AuthException ex)
            {
                return this.ToAuthError(ex);
            }
            catch (Exception ex)
            {
                await LogErroAsync(ex, "Erro ao excluir item da grade.");
                return StatusCode(500, new { message = "Erro interno no servidor." });
            }
        }

        [HttpPost("GerarTurmas/{id:long}")]
        public async Task<IActionResult> GerarTurmas(
            long id,
            [FromBody] GerarTurmasGradeHorarioViewModel model)
        {
            try
            {
                var operationalContext = await _operationalContextService.RequireScopeAsync("unit.turmas.write");

                if (id <= 0)
                    return BadRequest(new { message = "Id do item invalido." });

                if (model == null)
                    return BadRequest(new { message = "Informe o periodo para gerar as turmas." });

                if (model.DataFinal.Date < model.DataInicial.Date)
                    return BadRequest(new { message = "A data final nao pode ser menor que a data inicial." });

                var item = await _unitOfWork.GradeHorarioItemRepository.BuscarPorIdAsync(id);
                if (item == null)
                    return NotFound(new { message = "Item da grade nao encontrado." });

                EnsureItemNoContextoAtivo(item, operationalContext);

                if (!item.Ativa)
                    return BadRequest(new { message = "O item precisa estar ativo para gerar turmas." });

                var dataInicial = model.DataInicial.Date < item.DataInicioVigencia.Date
                    ? item.DataInicioVigencia.Date
                    : model.DataInicial.Date;

                var dataFinal = model.DataFinal.Date;
                if (item.DataFimVigencia.HasValue && dataFinal > item.DataFimVigencia.Value.Date)
                {
                    dataFinal = item.DataFimVigencia.Value.Date;
                }

                if (dataFinal < dataInicial)
                    return BadRequest(new { message = "O periodo informado esta fora da vigencia do item." });

                var geradas = 0;
                var ignoradas = 0;

                for (var data = dataInicial; data <= dataFinal; data = data.AddDays(1))
                {
                    if ((int)data.DayOfWeek != item.DiaSemana)
                        continue;

                    var existeConflito = await _unitOfWork.TurmaAulaRepository.ExisteConflitoAsync(
                        item.EstabelecimentoId,
                        item.FuncionarioId,
                        data,
                        item.HoraInicio,
                        item.HoraFim);

                    if (existeConflito)
                    {
                        ignoradas++;
                        continue;
                    }

                    var turma = new TurmaAula();
                    turma.AtualizarDados(
                        item.EstabelecimentoId,
                        item.ModalidadeId,
                        item.FuncionarioId,
                        item.Titulo,
                        item.Descricao,
                        data,
                        item.HoraInicio,
                        item.HoraFim,
                        item.CapacidadeMaxima,
                        item.PermiteListaEspera,
                        true);

                    await _unitOfWork.TurmaAulaRepository.Cadastrar(turma);
                    geradas++;
                }

                return Ok(new
                {
                    message = geradas > 0
                        ? "Turmas geradas com sucesso a partir do item da grade."
                        : ignoradas > 0
                            ? "Nenhuma nova turma foi gerada porque ja existem aulas conflitantes ou previamente criadas no periodo."
                            : "Nenhuma nova turma foi gerada porque o periodo informado nao contem datas compativeis com o dia da semana do item.",
                    data = new
                    {
                        geradas,
                        ignoradas
                    }
                });
            }
            catch (AuthException ex)
            {
                return this.ToAuthError(ex);
            }
            catch (Exception ex)
            {
                await LogErroAsync(ex, "Erro ao gerar turmas a partir do item da grade.");
                return StatusCode(500, new { message = "Erro interno no servidor." });
            }
        }

        private async Task<string?> ValidarItemAsync(
            GradeHorarioItemViewModel model,
            long? ignoreId = null)
        {
            if (model == null)
                return "Dados do item sao obrigatorios.";

            if (string.IsNullOrWhiteSpace(model.Titulo))
                return "O titulo do item e obrigatorio.";

            if (model.EstabelecimentoId <= 0 || model.ModalidadeId <= 0 || model.FuncionarioId <= 0)
                return "Estabelecimento, modalidade e coach sao obrigatorios.";

            if (model.DiaSemana < 0 || model.DiaSemana > 6)
                return "Dia da semana invalido.";

            if (model.CapacidadeMaxima <= 0)
                return "A capacidade maxima deve ser maior que zero.";

            if (model.HoraFim <= model.HoraInicio)
                return "O horario final deve ser maior que o horario inicial.";

            if (model.DataFimVigencia.HasValue && model.DataFimVigencia.Value.Date < model.DataInicioVigencia.Date)
                return "A data final da vigencia nao pode ser menor que a data inicial.";

            var estabelecimento = await _unitOfWork.EstabelecimentosRepository.BuscarPorId(model.EstabelecimentoId);
            if (estabelecimento == null)
                return "Estabelecimento nao encontrado.";

            var modalidade = await _unitOfWork.ModalidadesRepository.BuscarPorIdAsync(model.ModalidadeId);
            if (modalidade == null)
                return "Modalidade nao encontrada.";

            var funcionario = await _unitOfWork.FuncionariosRepository.BuscarPorIdAsync(model.FuncionarioId);
            if (funcionario == null || funcionario.EstabelecimentoId != model.EstabelecimentoId)
                return "Coach nao encontrado para esta unidade.";

            var existeConflito = await _unitOfWork.GradeHorarioItemRepository.ExisteConflitoAsync(
                model.EstabelecimentoId,
                model.FuncionarioId,
                model.DiaSemana,
                model.HoraInicio,
                model.HoraFim,
                ignoreId);

            if (existeConflito)
                return "Ja existe um item conflitante para este coach nesse horario.";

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

        private static void EnsureItemNoContextoAtivo(
            GradeHorarioItem item,
            OperationalContextSnapshotDto operationalContext)
        {
            if (item.EstabelecimentoId != operationalContext.ActiveEstabelecimentoId)
            {
                throw new AuthException(
                    AuthErrorCodes.NoContext,
                    "O item da grade informado nao pertence a unidade ativa da sessao.");
            }
        }
    }
}
