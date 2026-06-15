using AutoMapper;
using fourfit.Core.Auth.Contracts;
using fourfit.Core.Auth.Exceptions;
using fourfit.Core.Auth.Operational;
using fourfit.Core.TurmasAula;
using fourfit.Core.TurmasAula.Contracts;
using fourfit.Core.TurmasAula.Exceptions;
using fourfit.Domain.Entities;
using fourfit.Domain.Intefaces;
using fourfit.WebApi.Academia.ViewModels.Checkin;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace fourfit.WebApi.Academia.Controllers
{
    [Route("api/v1/[controller]")]
    [ApiController]
    [Authorize]
    public class CheckinController : ControllerBase
    {
        private static readonly string[] StatusValidos = ["Liberado", "Pendente"];
        private static readonly string[] OrigensValidas = ["Recepcao", "QrCode", "Aula", "OpenGym", "Manual"];

        private readonly ILogger<CheckinController> _logger;
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogsErrorRepository _logsErrorRepository;
        private readonly IMapper _mapper;
        private readonly IOperationalContextService _operationalContextService;
        private readonly ICheckinElegibilidadeService _checkinElegibilidadeService;
        private readonly IAlunoOperacoesApplicationService _alunoOperacoesApplicationService;

        public CheckinController(
            ILogger<CheckinController> logger,
            IUnitOfWork unitOfWork,
            ILogsErrorRepository logsErrorRepository,
            IMapper mapper,
            IOperationalContextService operationalContextService,
            ICheckinElegibilidadeService checkinElegibilidadeService,
            IAlunoOperacoesApplicationService alunoOperacoesApplicationService)
        {
            _logger = logger;
            _unitOfWork = unitOfWork;
            _logsErrorRepository = logsErrorRepository;
            _mapper = mapper;
            _operationalContextService = operationalContextService;
            _checkinElegibilidadeService = checkinElegibilidadeService;
            _alunoOperacoesApplicationService = alunoOperacoesApplicationService;
        }

        [HttpGet("ObterCheckins")]
        public async Task<IActionResult> ObterCheckins([FromQuery] string? search, [FromQuery] int? estabelecimentoId, [FromQuery] DateTime? data)
        {
            try
            {
                var operationalContext = await _operationalContextService.RequireScopeAsync(
                    "unit.checkin.read",
                    estabelecimentoId: estabelecimentoId);

                var checkins = await _unitOfWork.CheckinRepository.BuscarTodosAsync(
                    search,
                    operationalContext.ActiveEstabelecimentoId,
                    data);

                return Ok(checkins.Select(x => new
                {
                    x.Id,
                    x.ClienteAcademiaId,
                    clienteNome = x.ClienteAcademia!.NomeCliente,
                    x.EstabelecimentoId,
                    estabelecimentoNomeFantasia = x.Estabelecimento!.NomeFantasia,
                    x.TurmaAulaId,
                    turmaTitulo = x.TurmaAula != null ? x.TurmaAula.Titulo : null,
                    modalidadeDescricao = x.TurmaAula != null ? x.TurmaAula.Modalidade!.Descricao : null,
                    x.ReservaAulaId,
                    x.DataHoraCheckin,
                    x.Status,
                    x.Origem,
                    x.Observacao
                }));
            }
            catch (AuthException ex)
            {
                return this.ToAuthError(ex);
            }
            catch (Exception ex)
            {
                await LogErroAsync(ex, "Erro ao listar check-ins.");
                return StatusCode(500, new { message = "Erro interno no servidor." });
            }
        }

        [HttpGet("MeuHistorico")]
        public async Task<IActionResult> MeuHistorico([FromQuery] DateTime? dataInicial, CancellationToken cancellationToken)
        {
            try
            {
                var checkins = await _alunoOperacoesApplicationService.ListarMeuHistoricoAsync(dataInicial, cancellationToken);
                return Ok(checkins);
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
                await LogErroAsync(ex, "Erro ao listar historico do aluno autenticado.");
                return StatusCode(500, new { message = "Erro interno no servidor." });
            }
        }

        [HttpPost("Registrar")]
        public async Task<IActionResult> Registrar([FromBody] CheckinViewModel model)
        {
            try
            {
                if (model == null)
                    return BadRequest(new { message = "Dados do check-in sao obrigatorios." });

                var operationalContext = await _operationalContextService.RequireScopeAsync(
                    "unit.checkin.write",
                    estabelecimentoId: model.EstabelecimentoId);

                model.EstabelecimentoId = operationalContext.ActiveEstabelecimentoId;

                var cliente = await _unitOfWork.ClientesAcademiaRepository.BuscarPorIdAsync(model.ClienteAcademiaId);
                if (cliente == null)
                {
                    return NotFound(new { message = "Cliente da academia nao encontrado." });
                }

                var elegibilidade = await _checkinElegibilidadeService.AvaliarAsync(
                    new CheckinElegibilidadeAvaliacaoDto
                    {
                        ClienteAcademiaId = model.ClienteAcademiaId,
                        OperationalContext = operationalContext,
                        TurmaAulaId = model.TurmaAulaId,
                        ReservaAulaId = model.ReservaAulaId,
                        Origem = model.Origem
                    });

                if (!elegibilidade.PermiteRegistrar)
                {
                    return StatusCode(elegibilidade.HttpStatusCode, new
                    {
                        message = elegibilidade.Mensagem,
                        code = elegibilidade.Codigo,
                        motivos = elegibilidade.Motivos.Select(x => new
                        {
                            codigo = x.Codigo,
                            mensagem = x.Mensagem,
                            bloqueante = x.Bloqueante
                        })
                    });
                }

                var observacao = model.Observacao;
                var reservaId = elegibilidade.ReservaAulaIdResolvida;

                if (!string.Equals(elegibilidade.StatusCheckinSugerido, "Liberado", StringComparison.OrdinalIgnoreCase))
                {
                    observacao = string.IsNullOrWhiteSpace(observacao)
                        ? elegibilidade.Mensagem
                        : observacao;
                }

                var checkin = _mapper.Map<Checkin>(model);
                await _unitOfWork.ExecuteInTransactionAsync(async () =>
                {
                    if (elegibilidade.AtualizarReservaParaPresente && elegibilidade.ReservaAulaIdResolvida.HasValue)
                    {
                        var reserva = await _unitOfWork.ReservaAulaRepository.BuscarPorIdAsync(elegibilidade.ReservaAulaIdResolvida.Value);
                        if (reserva != null)
                        {
                            reserva.AtualizarStatus("Presente", reserva.Observacao);
                            await _unitOfWork.ReservaAulaRepository.Atualizar(reserva);
                        }
                    }

                    checkin.AtualizarDados(
                        model.ClienteAcademiaId,
                        operationalContext.ActiveEstabelecimentoId,
                        model.TurmaAulaId,
                        reservaId,
                        DateTime.Now,
                        elegibilidade.StatusCheckinSugerido,
                        elegibilidade.OrigemSugerida,
                        observacao);

                    await _unitOfWork.CheckinRepository.Cadastrar(checkin);
                });

                return Ok(new
                {
                    message = ObterMensagemCheckin(elegibilidade.StatusCheckinSugerido),
                    data = new
                    {
                        checkin.Id,
                        checkin.Status,
                        clienteNome = cliente!.NomeCliente,
                        checkin.Observacao
                    }
                });
            }
            catch (AuthException ex)
            {
                return this.ToAuthError(ex);
            }
            catch (Exception ex)
            {
                await LogErroAsync(ex, "Erro ao registrar check-in.");
                return StatusCode(500, new { message = "Erro interno no servidor." });
            }
        }

        [HttpPost("AlunoRegistrar")]
        public async Task<IActionResult> AlunoRegistrar([FromBody] AlunoCheckinViewModel model, CancellationToken cancellationToken)
        {
            try
            {
                if (model == null)
                {
                    return BadRequest(new { message = "Dados do check-in sao obrigatorios." });
                }

                var resultado = await _alunoOperacoesApplicationService.RegistrarCheckinAsync(
                    model.TurmaAulaId,
                    model.ReservaAulaId,
                    model.Origem,
                    model.Observacao,
                    cancellationToken);

                return Ok(new
                {
                    message = resultado.Message,
                    data = new
                    {
                        id = resultado.CheckinId,
                        status = resultado.Status,
                        clienteNome = resultado.ClienteNome,
                        resultado.Observacao
                    }
                });
            }
            catch (AuthException ex)
            {
                return this.ToAuthError(ex);
            }
            catch (OperacaoElegibilidadeException ex)
            {
                return StatusCode(ex.HttpStatusCode, new
                {
                    message = ex.Message,
                    code = ex.Code,
                    motivos = ex.Motivos.Select(x => new
                    {
                        codigo = x.Codigo,
                        mensagem = x.Mensagem,
                        bloqueante = x.Bloqueante
                    })
                });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                await LogErroAsync(ex, "Erro ao registrar check-in do aluno autenticado.");
                return StatusCode(500, new { message = "Erro interno no servidor." });
            }
        }

        [HttpPut("AtualizarStatus/{id:long}")]
        public async Task<IActionResult> AtualizarStatus(long id, [FromBody] CheckinViewModel model)
        {
            try
            {
                if (model == null)
                    return BadRequest(new { message = "Dados do check-in sao obrigatorios." });

                var operationalContext = await _operationalContextService.RequireScopeAsync("unit.checkin.write");

                if (id <= 0)
                    return BadRequest(new { message = "Id do check-in invalido." });

                var checkin = await _unitOfWork.CheckinRepository.BuscarPorIdAsync(id);
                if (checkin == null)
                    return NotFound(new { message = "Check-in nao encontrado." });

                EnsureCheckinNoContextoAtivo(checkin, operationalContext);

                var status = model.Status?.Trim();
                if (string.IsNullOrWhiteSpace(status) || !StatusValidos.Contains(status))
                    return BadRequest(new { message = "Status do check-in invalido." });

                var origem = string.IsNullOrWhiteSpace(model.Origem) ? checkin.Origem : model.Origem;
                var elegibilidade = await _checkinElegibilidadeService.AvaliarAsync(
                    new CheckinElegibilidadeAvaliacaoDto
                    {
                        ClienteAcademiaId = checkin.ClienteAcademiaId,
                        CheckinIdIgnorado = checkin.Id,
                        OperationalContext = operationalContext,
                        TurmaAulaId = checkin.TurmaAulaId,
                        ReservaAulaId = checkin.ReservaAulaId,
                        Origem = origem
                    });

                if (!elegibilidade.PermiteRegistrar)
                {
                    return StatusCode(elegibilidade.HttpStatusCode, new
                    {
                        message = elegibilidade.Mensagem,
                        code = elegibilidade.Codigo,
                        motivos = elegibilidade.Motivos.Select(x => new
                        {
                            codigo = x.Codigo,
                            mensagem = x.Mensagem,
                            bloqueante = x.Bloqueante
                        })
                    });
                }

                if (!string.Equals(status, elegibilidade.StatusCheckinSugerido, StringComparison.OrdinalIgnoreCase))
                {
                    return Conflict(new
                    {
                        message = "O status solicitado diverge da decisao operacional oficial de check-in.",
                        code = "STATUS_CHECKIN_DIVERGENTE_DA_ELEGIBILIDADE",
                        statusSugerido = elegibilidade.StatusCheckinSugerido
                    });
                }

                await _unitOfWork.ExecuteInTransactionAsync(async () =>
                {
                    if (elegibilidade.AtualizarReservaParaPresente && elegibilidade.ReservaAulaIdResolvida.HasValue)
                    {
                        var reserva = await _unitOfWork.ReservaAulaRepository.BuscarPorIdAsync(elegibilidade.ReservaAulaIdResolvida.Value);
                        if (reserva != null)
                        {
                            reserva.AtualizarStatus("Presente", reserva.Observacao);
                            await _unitOfWork.ReservaAulaRepository.Atualizar(reserva);
                        }
                    }

                    checkin.AtualizarStatus(status, model.Observacao);
                    checkin.Origem = elegibilidade.OrigemSugerida;
                    await _unitOfWork.CheckinRepository.Atualizar(checkin);
                });

                return Ok(new { message = "Status do check-in atualizado com sucesso." });
            }
            catch (AuthException ex)
            {
                return this.ToAuthError(ex);
            }
            catch (Exception ex)
            {
                await LogErroAsync(ex, "Erro ao atualizar status do check-in.");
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

        private static void EnsureCheckinNoContextoAtivo(
            Checkin checkin,
            OperationalContextSnapshotDto operationalContext)
        {
            if (checkin.EstabelecimentoId != operationalContext.ActiveEstabelecimentoId)
            {
                throw new AuthException(
                    AuthErrorCodes.NoContext,
                    "O check-in informado nao pertence a unidade ativa da sessao.");
            }
        }

        private static string ObterMensagemCheckin(string? statusCheckinSugerido)
        {
            return string.Equals(statusCheckinSugerido, "Pendente", StringComparison.OrdinalIgnoreCase)
                ? "Check-in registrado como pendente."
                : "Check-in registrado com sucesso.";
        }
    }
}
