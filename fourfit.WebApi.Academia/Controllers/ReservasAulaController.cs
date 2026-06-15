using AutoMapper;
using fourfit.Core.Auth.Contracts;
using fourfit.Core.Auth.Exceptions;
using fourfit.Core.Auth.Operational;
using fourfit.Core.TurmasAula;
using fourfit.Core.TurmasAula.Contracts;
using fourfit.Core.TurmasAula.Exceptions;
using fourfit.Domain.Entities;
using fourfit.Domain.Intefaces;
using fourfit.WebApi.Academia.ViewModels.ReservasAula;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace fourfit.WebApi.Academia.Controllers
{
    [Route("api/v1/[controller]")]
    [ApiController]
    [Authorize]
    public class ReservasAulaController : ControllerBase
    {
        private static readonly string[] StatusValidos =
        [
            "Reservada",
            "ListaEspera",
            "Cancelada",
            "Presente",
            "NoShow"
        ];

        private readonly ILogger<ReservasAulaController> _logger;
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogsErrorRepository _logsErrorRepository;
        private readonly IMapper _mapper;
        private readonly IOperationalContextService _operationalContextService;
        private readonly IReservaElegibilidadeService _reservaElegibilidadeService;
        private readonly IAlunoOperacoesApplicationService _alunoOperacoesApplicationService;

        public ReservasAulaController(
            ILogger<ReservasAulaController> logger,
            IUnitOfWork unitOfWork,
            ILogsErrorRepository logsErrorRepository,
            IMapper mapper,
            IOperationalContextService operationalContextService,
            IReservaElegibilidadeService reservaElegibilidadeService,
            IAlunoOperacoesApplicationService alunoOperacoesApplicationService)
        {
            _logger = logger;
            _unitOfWork = unitOfWork;
            _logsErrorRepository = logsErrorRepository;
            _mapper = mapper;
            _operationalContextService = operationalContextService;
            _reservaElegibilidadeService = reservaElegibilidadeService;
            _alunoOperacoesApplicationService = alunoOperacoesApplicationService;
        }

        [HttpGet("ObterReservasPorTurma/{turmaId:long}")]
        public async Task<IActionResult> ObterReservasPorTurma(long turmaId)
        {
            try
            {
                var operationalContext = await _operationalContextService.RequireScopeAsync("unit.reservas.read");

                if (turmaId <= 0)
                    return BadRequest(new { message = "Id da turma invalido." });

                var turma = await _unitOfWork.TurmaAulaRepository.BuscarPorIdAsync(turmaId);
                if (turma == null)
                    return NotFound(new { message = "Turma nao encontrada." });

                EnsureTurmaNoContextoAtivo(turma, operationalContext);

                var reservas = await _unitOfWork.ReservaAulaRepository.BuscarPorTurmaAsync(turmaId);
                return Ok(reservas.Select(x => new
                {
                    x.Id,
                    x.TurmaAulaId,
                    turmaTitulo = x.TurmaAula!.Titulo,
                    x.ClienteAcademiaId,
                    clienteNome = x.ClienteAcademia!.NomeCliente,
                    x.Status,
                    x.DataReserva,
                    x.Observacao
                }));
            }
            catch (AuthException ex)
            {
                return this.ToAuthError(ex);
            }
            catch (Exception ex)
            {
                await LogErroAsync(ex, "Erro ao listar reservas da turma.");
                return StatusCode(500, new { message = "Erro interno no servidor." });
            }
        }

        [HttpGet("ObterReservasPorCliente/{clienteId:long}")]
        public async Task<IActionResult> ObterReservasPorCliente(long clienteId)
        {
            try
            {
                var operationalContext = await _operationalContextService.RequireScopeAsync("unit.reservas.read");

                if (clienteId <= 0)
                    return BadRequest(new { message = "Id do cliente invalido." });

                var cliente = await _unitOfWork.ClientesAcademiaRepository.BuscarPorIdAsync(clienteId);
                if (cliente == null)
                    return NotFound(new { message = "Cliente da academia nao encontrado." });

                EnsureClienteNoContextoAtivo(cliente, operationalContext);

                var reservas = await _unitOfWork.ReservaAulaRepository.BuscarPorClienteAsync(clienteId);
                return Ok(reservas
                    .Where(x => x.TurmaAula?.EstabelecimentoId == operationalContext.ActiveEstabelecimentoId)
                    .Select(x => new
                    {
                        x.Id,
                        x.TurmaAulaId,
                        turmaTitulo = x.TurmaAula!.Titulo,
                        dataAula = x.TurmaAula.DataAula,
                        horaInicio = x.TurmaAula.HoraInicio.ToString(@"hh\:mm"),
                        horaFim = x.TurmaAula.HoraFim.ToString(@"hh\:mm"),
                        estabelecimentoNomeFantasia = x.TurmaAula.Estabelecimento!.NomeFantasia,
                        modalidadeDescricao = x.TurmaAula.Modalidade!.Descricao,
                        coachNome = x.TurmaAula.Funcionario!.NomeFuncionario,
                        x.ClienteAcademiaId,
                        x.Status,
                        x.DataReserva,
                        x.Observacao
                    }));
            }
            catch (AuthException ex)
            {
                return this.ToAuthError(ex);
            }
            catch (Exception ex)
            {
                await LogErroAsync(ex, "Erro ao listar reservas do cliente.");
                return StatusCode(500, new { message = "Erro interno no servidor." });
            }
        }

        [HttpGet("MinhasReservas")]
        public async Task<IActionResult> MinhasReservas(CancellationToken cancellationToken)
        {
            try
            {
                var reservas = await _alunoOperacoesApplicationService.ListarMinhasReservasAsync(cancellationToken);
                return Ok(reservas);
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
                await LogErroAsync(ex, "Erro ao listar reservas do aluno autenticado.");
                return StatusCode(500, new { message = "Erro interno no servidor." });
            }
        }

        [HttpPost("AlunoReservar")]
        public async Task<IActionResult> AlunoReservar([FromBody] AlunoReservaViewModel model, CancellationToken cancellationToken)
        {
            try
            {
                if (model == null)
                {
                    return BadRequest(new { message = "Dados da reserva sao obrigatorios." });
                }

                var resultado = await _alunoOperacoesApplicationService.ReservarAsync(
                    model.TurmaAulaId,
                    model.Observacao,
                    cancellationToken);

                return Ok(new
                {
                    message = resultado.Message,
                    data = new
                    {
                        id = resultado.ReservaId,
                        status = resultado.Status
                    }
                });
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
                await LogErroAsync(ex, "Erro ao reservar aula para o aluno autenticado.");
                return StatusCode(500, new { message = "Erro interno no servidor." });
            }
        }

        [HttpPost("Cadastrar")]
        public async Task<IActionResult> Cadastrar([FromBody] ReservaAulaViewModel model)
        {
            try
            {
                if (model == null)
                    return BadRequest(new { message = "Dados da reserva sao obrigatorios." });

                var operationalContext = await _operationalContextService.RequireScopeAsync("unit.reservas.write");

                var elegibilidade = await _reservaElegibilidadeService.AvaliarAsync(
                    new ReservaElegibilidadeAvaliacaoDto
                    {
                        ClienteAcademiaId = model.ClienteAcademiaId,
                        TurmaAulaId = model.TurmaAulaId,
                        OperationalContext = operationalContext
                    });

                if (!elegibilidade.Permitido)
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

                var reserva = _mapper.Map<ReservaAula>(model);
                reserva.AtualizarDados(
                    model.TurmaAulaId,
                    model.ClienteAcademiaId,
                    elegibilidade.StatusReservaSugerido ?? "Reservada",
                    DateTime.Now,
                    model.Observacao);

                await _unitOfWork.ReservaAulaRepository.Cadastrar(reserva);

                return Ok(new
                {
                    message = string.Equals(elegibilidade.StatusReservaSugerido, "ListaEspera", StringComparison.OrdinalIgnoreCase)
                        ? "Turma lotada. Cliente adicionado na lista de espera."
                        : "Reserva cadastrada com sucesso.",
                    data = new
                    {
                        reserva.Id,
                        reserva.Status
                    }
                });
            }
            catch (AuthException ex)
            {
                return this.ToAuthError(ex);
            }
            catch (Exception ex)
            {
                await LogErroAsync(ex, "Erro ao cadastrar reserva de aula.");
                return StatusCode(500, new { message = "Erro interno no servidor." });
            }
        }

        [HttpDelete("MinhasReservas/{id:long}")]
        public async Task<IActionResult> CancelarMinhaReserva(long id, CancellationToken cancellationToken)
        {
            try
            {
                var resultado = await _alunoOperacoesApplicationService.CancelarReservaAsync(id, cancellationToken);
                return Ok(new
                {
                    message = resultado.Message,
                    data = new
                    {
                        id = resultado.ReservaId,
                        status = resultado.Status
                    }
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
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                await LogErroAsync(ex, "Erro ao cancelar reserva do aluno autenticado.");
                return StatusCode(500, new { message = "Erro interno no servidor." });
            }
        }

        [HttpPut("AtualizarStatus/{id:long}")]
        public async Task<IActionResult> AtualizarStatus(long id, [FromBody] ReservaAulaViewModel model)
        {
            try
            {
                if (model == null)
                    return BadRequest(new { message = "Dados da reserva sao obrigatorios." });

                var operationalContext = await _operationalContextService.RequireScopeAsync("unit.reservas.write");

                if (id <= 0)
                    return BadRequest(new { message = "Id da reserva invalido." });

                var reserva = await _unitOfWork.ReservaAulaRepository.BuscarPorIdAsync(id);
                if (reserva == null)
                    return NotFound(new { message = "Reserva nao encontrada." });

                EnsureReservaNoContextoAtivo(reserva, operationalContext);

                var status = model.Status?.Trim();
                if (string.IsNullOrWhiteSpace(status) || !StatusValidos.Contains(status))
                    return BadRequest(new { message = "Status da reserva invalido." });

                if (string.Equals(status, "Presente", StringComparison.OrdinalIgnoreCase))
                {
                    return UnprocessableEntity(new
                    {
                        message = "Reserva so pode ser marcada como Presente pelo fluxo oficial de check-in.",
                        code = "RESERVA_PRESENCA_EXIGE_CHECKIN_OFICIAL"
                    });
                }

                if (string.Equals(status, "Reservada", StringComparison.OrdinalIgnoreCase) ||
                    string.Equals(status, "ListaEspera", StringComparison.OrdinalIgnoreCase))
                {
                    var elegibilidade = await _reservaElegibilidadeService.AvaliarAsync(
                        new ReservaElegibilidadeAvaliacaoDto
                        {
                            ClienteAcademiaId = reserva.ClienteAcademiaId,
                            TurmaAulaId = reserva.TurmaAulaId,
                            ReservaAulaIdIgnorada = reserva.Id,
                            OperationalContext = operationalContext
                        });

                    if (!elegibilidade.Permitido)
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

                    var statusSugerido = elegibilidade.StatusReservaSugerido ?? "Reservada";
                    if (!string.Equals(status, statusSugerido, StringComparison.OrdinalIgnoreCase))
                    {
                        return Conflict(new
                        {
                            message = "O status solicitado diverge da decisao operacional oficial de reserva.",
                            code = "STATUS_RESERVA_DIVERGENTE_DA_ELEGIBILIDADE",
                            statusSugerido
                        });
                    }
                }

                reserva.AtualizarStatus(status, model.Observacao);
                await _unitOfWork.ReservaAulaRepository.Atualizar(reserva);
                await _unitOfWork.CommitAsync();

                if (status == "Cancelada" || status == "NoShow")
                {
                    await PromoverListaEsperaAsync(reserva.TurmaAulaId, operationalContext.ActiveEstabelecimentoId);
                }

                return Ok(new { message = "Status da reserva atualizado com sucesso." });
            }
            catch (AuthException ex)
            {
                return this.ToAuthError(ex);
            }
            catch (Exception ex)
            {
                await LogErroAsync(ex, "Erro ao atualizar status da reserva.");
                return StatusCode(500, new { message = "Erro interno no servidor." });
            }
        }

        [HttpDelete("Cancelar/{id:long}")]
        public async Task<IActionResult> Cancelar(long id)
        {
            try
            {
                var operationalContext = await _operationalContextService.RequireScopeAsync("unit.reservas.write");

                if (id <= 0)
                    return BadRequest(new { message = "Id da reserva invalido." });

                var reserva = await _unitOfWork.ReservaAulaRepository.BuscarPorIdAsync(id);
                if (reserva == null)
                    return NotFound(new { message = "Reserva nao encontrada." });

                EnsureReservaNoContextoAtivo(reserva, operationalContext);

                reserva.AtualizarStatus("Cancelada", reserva.Observacao);
                await _unitOfWork.ReservaAulaRepository.Atualizar(reserva);
                await _unitOfWork.CommitAsync();

                await PromoverListaEsperaAsync(reserva.TurmaAulaId, operationalContext.ActiveEstabelecimentoId);

                return Ok(new { message = "Reserva cancelada com sucesso." });
            }
            catch (AuthException ex)
            {
                return this.ToAuthError(ex);
            }
            catch (Exception ex)
            {
                await LogErroAsync(ex, "Erro ao cancelar reserva.");
                return StatusCode(500, new { message = "Erro interno no servidor." });
            }
        }

        private async Task PromoverListaEsperaAsync(long turmaAulaId, int estabelecimentoId)
        {
            var turma = await _unitOfWork.TurmaAulaRepository.BuscarPorIdAsync(turmaAulaId);
            if (turma == null || turma.EstabelecimentoId != estabelecimentoId)
                return;

            var ocupacao = await _unitOfWork.ReservaAulaRepository.ContarReservasOcupandoVagaAsync(turmaAulaId);
            if (ocupacao >= turma.CapacidadeMaxima)
                return;

            var espera = await _unitOfWork.ReservaAulaRepository.BuscarPrimeiraListaEsperaAsync(turmaAulaId);
            if (espera == null)
                return;

            espera.AtualizarStatus("Reservada", espera.Observacao);
            await _unitOfWork.ReservaAulaRepository.Atualizar(espera);
            await _unitOfWork.CommitAsync();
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

        private static void EnsureClienteNoContextoAtivo(
            ClientesAcademia cliente,
            OperationalContextSnapshotDto operationalContext)
        {
            if (cliente.EmpresaId != operationalContext.ActiveEmpresaId ||
                cliente.EstabelecimentoId != operationalContext.ActiveEstabelecimentoId)
            {
                throw new AuthException(
                    AuthErrorCodes.NoContext,
                    "O cliente informado nao pertence a unidade ativa da sessao.");
            }
        }

        private static void EnsureReservaNoContextoAtivo(
            ReservaAula reserva,
            OperationalContextSnapshotDto operationalContext)
        {
            if (reserva.TurmaAula?.EstabelecimentoId != operationalContext.ActiveEstabelecimentoId)
            {
                throw new AuthException(
                    AuthErrorCodes.NoContext,
                    "A reserva informada nao pertence a unidade ativa da sessao.");
            }
        }
    }
}
