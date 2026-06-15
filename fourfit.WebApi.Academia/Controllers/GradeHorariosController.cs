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
    public class GradeHorariosController : ControllerBase
    {
        private readonly ILogger<GradeHorariosController> _logger;
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogsErrorRepository _logsErrorRepository;
        private readonly IMapper _mapper;
        private readonly IOperationalContextService _operationalContextService;

        public GradeHorariosController(
            ILogger<GradeHorariosController> logger,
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

        [HttpGet("ObterGrades")]
        public async Task<IActionResult> ObterGrades(
            [FromQuery] string? search,
            [FromQuery] int? estabelecimentoId)
        {
            try
            {
                var operationalContext = await _operationalContextService.RequireScopeAsync(
                    "unit.turmas.read",
                    estabelecimentoId: estabelecimentoId);

                var grades = await _unitOfWork.GradeHorarioRepository.BuscarTodosAsync(
                    search,
                    operationalContext.ActiveEstabelecimentoId);

                return Ok(grades.Select(x => new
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
                    x.DataInicioVigencia,
                    x.DataFimVigencia,
                    x.CapacidadeMaxima,
                    x.PermiteListaEspera,
                    x.Ativa,
                    horariosSemana = (x.HorariosSemana ?? [])
                        .OrderBy(h => h.DiaSemana)
                        .ThenBy(h => h.HoraInicio)
                        .Select(h => new
                        {
                            h.Id,
                            h.DiaSemana,
                            h.HoraInicio,
                            h.HoraFim,
                            h.Ativo
                        })
                }));
            }
            catch (AuthException ex)
            {
                return this.ToAuthError(ex);
            }
            catch (Exception ex)
            {
                await LogErroAsync(ex, "Erro ao listar grades de horario.");
                return StatusCode(500, new { message = "Erro interno no servidor." });
            }
        }

        [HttpPost("Cadastrar")]
        public async Task<IActionResult> Cadastrar([FromBody] GradeHorarioViewModel model)
        {
            try
            {
                if (model == null)
                    return BadRequest(new { message = "Dados da grade sao obrigatorios." });

                var operationalContext = await _operationalContextService.RequireScopeAsync(
                    "unit.turmas.write",
                    estabelecimentoId: model.EstabelecimentoId);

                model.EstabelecimentoId = operationalContext.ActiveEstabelecimentoId;

                var validationMessage = await ValidarGradeAsync(model);
                if (validationMessage != null)
                    return BadRequest(new { message = validationMessage });

                var grade = _mapper.Map<GradeHorario>(model);
                grade.AtualizarDados(
                    operationalContext.ActiveEstabelecimentoId,
                    model.ModalidadeId,
                    model.FuncionarioId,
                    model.Titulo,
                    model.Descricao,
                    model.DataInicioVigencia,
                    model.DataFimVigencia,
                    model.CapacidadeMaxima,
                    model.PermiteListaEspera,
                    model.Ativa);

                grade.HorariosSemana = model.HorariosSemana
                    .Select(item =>
                    {
                        var horario = _mapper.Map<GradeHorarioDiaSemana>(item);
                        horario.AtualizarDados(
                            item.DiaSemana,
                            item.HoraInicio,
                            item.HoraFim,
                            item.Ativo);
                        return horario;
                    })
                    .ToList();

                await _unitOfWork.GradeHorarioRepository.Cadastrar(grade);

                return Ok(new
                {
                    message = "Grade de horario cadastrada com sucesso.",
                    data = new { grade.Id }
                });
            }
            catch (AuthException ex)
            {
                return this.ToAuthError(ex);
            }
            catch (Exception ex)
            {
                await LogErroAsync(ex, "Erro ao cadastrar grade de horario.");
                return StatusCode(500, new { message = "Erro interno no servidor." });
            }
        }

        [HttpPut("Atualizar/{id:long}")]
        public async Task<IActionResult> Atualizar(long id, [FromBody] GradeHorarioViewModel model)
        {
            try
            {
                if (model == null)
                    return BadRequest(new { message = "Dados da grade sao obrigatorios." });

                var operationalContext = await _operationalContextService.RequireScopeAsync(
                    "unit.turmas.write",
                    estabelecimentoId: model.EstabelecimentoId);

                if (id <= 0)
                    return BadRequest(new { message = "Id da grade invalido." });

                var grade = await _unitOfWork.GradeHorarioRepository.BuscarPorIdAsync(id);
                if (grade == null)
                    return NotFound(new { message = "Grade nao encontrada." });

                EnsureGradeNoContextoAtivo(grade, operationalContext);

                model.EstabelecimentoId = operationalContext.ActiveEstabelecimentoId;

                var validationMessage = await ValidarGradeAsync(model, id);
                if (validationMessage != null)
                    return BadRequest(new { message = validationMessage });

                grade.AtualizarDados(
                    operationalContext.ActiveEstabelecimentoId,
                    model.ModalidadeId,
                    model.FuncionarioId,
                    model.Titulo,
                    model.Descricao,
                    model.DataInicioVigencia,
                    model.DataFimVigencia,
                    model.CapacidadeMaxima,
                    model.PermiteListaEspera,
                    model.Ativa);

                grade.HorariosSemana?.Clear();
                grade.HorariosSemana = model.HorariosSemana
                    .Select(item =>
                    {
                        var horario = _mapper.Map<GradeHorarioDiaSemana>(item);
                        horario.AtualizarDados(
                            item.DiaSemana,
                            item.HoraInicio,
                            item.HoraFim,
                            item.Ativo);
                        return horario;
                    })
                    .ToList();

                await _unitOfWork.GradeHorarioRepository.Atualizar(grade);
                await _unitOfWork.CommitAsync();

                return Ok(new { message = "Grade de horario atualizada com sucesso." });
            }
            catch (AuthException ex)
            {
                return this.ToAuthError(ex);
            }
            catch (Exception ex)
            {
                await LogErroAsync(ex, "Erro ao atualizar grade de horario.");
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
                    return BadRequest(new { message = "Id da grade invalido." });

                var grade = await _unitOfWork.GradeHorarioRepository.BuscarPorIdAsync(id);
                if (grade == null)
                    return NotFound(new { message = "Grade nao encontrada." });

                EnsureGradeNoContextoAtivo(grade, operationalContext);

                await _unitOfWork.GradeHorarioRepository.Excluir(id);
                return Ok(new { message = "Grade de horario excluida com sucesso." });
            }
            catch (AuthException ex)
            {
                return this.ToAuthError(ex);
            }
            catch (Exception ex)
            {
                await LogErroAsync(ex, "Erro ao excluir grade de horario.");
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
                    return BadRequest(new { message = "Id da grade invalido." });

                if (model == null)
                    return BadRequest(new { message = "Informe o periodo para gerar as turmas." });

                if (model.DataFinal.Date < model.DataInicial.Date)
                    return BadRequest(new { message = "A data final nao pode ser menor que a data inicial." });

                var grade = await _unitOfWork.GradeHorarioRepository.BuscarPorIdAsync(id);
                if (grade == null)
                    return NotFound(new { message = "Grade nao encontrada." });

                EnsureGradeNoContextoAtivo(grade, operationalContext);

                if (!grade.Ativa)
                    return BadRequest(new { message = "A grade precisa estar ativa para gerar turmas." });

                var horariosAtivos = (grade.HorariosSemana ?? [])
                    .Where(x => x.Ativo)
                    .OrderBy(x => x.DiaSemana)
                    .ThenBy(x => x.HoraInicio)
                    .ToList();

                if (!horariosAtivos.Any())
                    return BadRequest(new { message = "A grade nao possui horarios ativos para gerar turmas." });

                var dataInicial = model.DataInicial.Date < grade.DataInicioVigencia.Date
                    ? grade.DataInicioVigencia.Date
                    : model.DataInicial.Date;

                var dataFinal = model.DataFinal.Date;
                if (grade.DataFimVigencia.HasValue && dataFinal > grade.DataFimVigencia.Value.Date)
                {
                    dataFinal = grade.DataFimVigencia.Value.Date;
                }

                if (dataFinal < dataInicial)
                    return BadRequest(new { message = "O periodo informado esta fora da vigencia da grade." });

                var geradas = 0;
                var ignoradas = 0;

                for (var data = dataInicial; data <= dataFinal; data = data.AddDays(1))
                {
                    var diaSemana = (int)data.DayOfWeek;
                    var horariosDoDia = horariosAtivos.Where(x => x.DiaSemana == diaSemana);

                    foreach (var horario in horariosDoDia)
                    {
                        var existe = await _unitOfWork.TurmaAulaRepository.ExisteTurmaGeradaDaGradeAsync(
                            grade.Id,
                            data,
                            horario.HoraInicio,
                            horario.HoraFim);

                        if (existe)
                        {
                            ignoradas++;
                            continue;
                        }

                        var turma = new TurmaAula();
                        turma.AtualizarDados(
                            grade.EstabelecimentoId,
                            grade.ModalidadeId,
                            grade.FuncionarioId,
                            grade.Titulo,
                            grade.Descricao,
                            data,
                            horario.HoraInicio,
                            horario.HoraFim,
                            grade.CapacidadeMaxima,
                            grade.PermiteListaEspera,
                            true,
                            grade.Id);

                        await _unitOfWork.TurmaAulaRepository.Cadastrar(turma);
                        geradas++;
                    }
                }

                return Ok(new
                {
                    message = geradas > 0
                        ? "Turmas geradas com sucesso a partir da grade."
                        : "Nenhuma nova turma foi gerada para o periodo informado.",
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
                await LogErroAsync(ex, "Erro ao gerar turmas a partir da grade de horario.");
                return StatusCode(500, new { message = "Erro interno no servidor." });
            }
        }

        private async Task<string?> ValidarGradeAsync(
            GradeHorarioViewModel model,
            long? ignoreId = null)
        {
            if (model == null)
                return "Dados da grade sao obrigatorios.";

            if (string.IsNullOrWhiteSpace(model.Titulo))
                return "O titulo da grade e obrigatorio.";

            if (model.EstabelecimentoId <= 0 || model.ModalidadeId <= 0 || model.FuncionarioId <= 0)
                return "Estabelecimento, modalidade e coach sao obrigatorios.";

            if (model.CapacidadeMaxima <= 0)
                return "A capacidade maxima deve ser maior que zero.";

            if (model.DataFimVigencia.HasValue && model.DataFimVigencia.Value.Date < model.DataInicioVigencia.Date)
                return "A data final da vigencia nao pode ser menor que a data inicial.";

            if (model.HorariosSemana == null || !model.HorariosSemana.Any())
                return "Cadastre ao menos um horario na grade.";

            foreach (var horario in model.HorariosSemana)
            {
                if (horario.DiaSemana < 0 || horario.DiaSemana > 6)
                    return "Dia da semana invalido na grade.";

                if (horario.HoraFim <= horario.HoraInicio)
                    return "O horario final deve ser maior que o horario inicial.";
            }

            var conflitosInternos = model.HorariosSemana
                .GroupBy(x => x.DiaSemana)
                .Any(grupo =>
                {
                    var horarios = grupo
                        .OrderBy(x => x.HoraInicio)
                        .ToList();

                    for (var i = 0; i < horarios.Count - 1; i++)
                    {
                        if (horarios[i].HoraFim > horarios[i + 1].HoraInicio)
                        {
                            return true;
                        }
                    }

                    return false;
                });

            if (conflitosInternos)
                return "Existem horarios conflitantes no mesmo dia da semana.";

            var estabelecimento = await _unitOfWork.EstabelecimentosRepository.BuscarPorId(model.EstabelecimentoId);
            if (estabelecimento == null)
                return "Estabelecimento nao encontrado.";

            var modalidade = await _unitOfWork.ModalidadesRepository.BuscarPorIdAsync(model.ModalidadeId);
            if (modalidade == null)
                return "Modalidade nao encontrada.";

            var funcionario = await _unitOfWork.FuncionariosRepository.BuscarPorIdAsync(model.FuncionarioId);
            if (funcionario == null || funcionario.EstabelecimentoId != model.EstabelecimentoId)
                return "Coach nao encontrado para esta unidade.";

            var horariosEntidade = model.HorariosSemana.Select(item =>
            {
                var horario = new GradeHorarioDiaSemana();
                horario.AtualizarDados(item.DiaSemana, item.HoraInicio, item.HoraFim, item.Ativo);
                return horario;
            });

            var existeConflito = await _unitOfWork.GradeHorarioRepository.ExisteConflitoAsync(
                model.EstabelecimentoId,
                model.FuncionarioId,
                horariosEntidade,
                ignoreId);

            if (existeConflito)
                return "Ja existe uma grade conflitante para este coach em um dos horarios informados.";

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

        private static void EnsureGradeNoContextoAtivo(
            GradeHorario grade,
            OperationalContextSnapshotDto operationalContext)
        {
            if (grade.EstabelecimentoId != operationalContext.ActiveEstabelecimentoId)
            {
                throw new AuthException(
                    AuthErrorCodes.NoContext,
                    "A grade informada nao pertence a unidade ativa da sessao.");
            }
        }
    }
}
