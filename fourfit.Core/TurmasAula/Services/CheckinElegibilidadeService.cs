using fourfit.Core.Auth.Contracts;
using fourfit.Core.Auth.Exceptions;
using fourfit.Core.TurmasAula.Contracts;
using fourfit.Domain.Intefaces;

namespace fourfit.Core.TurmasAula.Services
{
    public sealed class CheckinElegibilidadeService : ICheckinElegibilidadeService
    {
        private static readonly string[] OrigensValidas = ["Recepcao", "QrCode", "Aula", "OpenGym", "Manual"];

        private readonly IUnitOfWork _unitOfWork;
        private readonly IAlunoElegibilidadeService _alunoElegibilidadeService;

        public CheckinElegibilidadeService(
            IUnitOfWork unitOfWork,
            IAlunoElegibilidadeService alunoElegibilidadeService)
        {
            _unitOfWork = unitOfWork;
            _alunoElegibilidadeService = alunoElegibilidadeService;
        }

        public async Task<CheckinElegibilidadeResultadoDto> AvaliarAsync(
            CheckinElegibilidadeAvaliacaoDto request,
            CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(request);

            if (request.ClienteAcademiaId <= 0 || request.OperationalContext.ActiveEstabelecimentoId <= 0)
            {
                return Rejeitado(
                    400,
                    "CHECKIN_PARAMETROS_INVALIDOS",
                    "Cliente da academia e estabelecimento sao obrigatorios.",
                    CriarMotivo(
                        MotivoBloqueioOperacional.ClienteNaoEncontrado,
                        "CHECKIN_PARAMETROS_INVALIDOS",
                        "Cliente da academia e estabelecimento sao obrigatorios."));
            }

            if (!string.IsNullOrWhiteSpace(request.Origem) && !OrigensValidas.Contains(request.Origem.Trim()))
            {
                return Rejeitado(
                    400,
                    "ORIGEM_CHECKIN_INVALIDA",
                    "Origem do check-in invalida.",
                    CriarMotivo(
                        MotivoBloqueioOperacional.OrigemCheckinInvalida,
                        "ORIGEM_CHECKIN_INVALIDA",
                        "Origem do check-in invalida."));
            }

            if (await _unitOfWork.CheckinRepository.ExisteCheckinRecenteAsync(
                    request.ClienteAcademiaId,
                    request.OperationalContext.ActiveEstabelecimentoId,
                    ignoreCheckinId: request.CheckinIdIgnorado))
            {
                return Rejeitado(
                    409,
                    "CHECKIN_RECENTE_EXISTENTE",
                    "Ja existe um check-in recente para este aluno nesta unidade.",
                    CriarMotivo(
                        MotivoBloqueioOperacional.CheckinRecenteExistente,
                        "CHECKIN_RECENTE_EXISTENTE",
                        "Ja existe um check-in recente para este aluno nesta unidade."));
            }

            Domain.Entities.TurmaAula? turma = null;
            Domain.Entities.ReservaAula? reserva = null;

            if (request.TurmaAulaId.HasValue)
            {
                turma = await _unitOfWork.TurmaAulaRepository.BuscarPorIdAsync(request.TurmaAulaId.Value);
                if (turma == null)
                {
                    throw new KeyNotFoundException("Turma nao encontrada.");
                }

                EnsureTurmaNoContextoAtivo(turma, request.OperationalContext.ActiveEstabelecimentoId);

                if (!turma.Ativa)
                {
                    return Rejeitado(
                        400,
                        "TURMA_INATIVA",
                        "A turma informada esta inativa.",
                        CriarMotivo(
                            MotivoBloqueioOperacional.TurmaInativa,
                            "TURMA_INATIVA",
                            "A turma informada esta inativa."));
                }

                var jaPossuiCheckinNoDia = await _unitOfWork.CheckinRepository.ExisteCheckinDeAulaNoDiaAsync(
                    request.ClienteAcademiaId,
                    turma.DataAula,
                    request.TurmaAulaId,
                    request.CheckinIdIgnorado);

                if (jaPossuiCheckinNoDia)
                {
                    return Rejeitado(
                        409,
                        "CHECKIN_CONFLITANTE_NO_DIA",
                        "O aluno ja participou de uma aula neste dia.",
                        CriarMotivo(
                            MotivoBloqueioOperacional.CheckinConflitanteNoDia,
                            "CHECKIN_CONFLITANTE_NO_DIA",
                            "O aluno ja participou de uma aula neste dia."));
                }

                var jaPossuiReservaNoDia = await _unitOfWork.ReservaAulaRepository.ExisteReservaAtivaNoDiaAsync(
                    request.ClienteAcademiaId,
                    turma.DataAula,
                    request.TurmaAulaId);

                if (jaPossuiReservaNoDia && !request.ReservaAulaId.HasValue)
                {
                    return Rejeitado(
                        409,
                        "RESERVA_CONFLITANTE_NO_DIA",
                        "O aluno ja possui outra aula reservada neste dia.",
                        CriarMotivo(
                            MotivoBloqueioOperacional.ReservaConflitanteNoDia,
                            "RESERVA_CONFLITANTE_NO_DIA",
                            "O aluno ja possui outra aula reservada neste dia."));
                }
            }

            if (request.ReservaAulaId.HasValue)
            {
                reserva = await _unitOfWork.ReservaAulaRepository.BuscarPorIdAsync(request.ReservaAulaId.Value);
                if (reserva == null)
                {
                    throw new KeyNotFoundException("Reserva de aula nao encontrada.");
                }

                if (reserva.ClienteAcademiaId != request.ClienteAcademiaId)
                {
                    return Rejeitado(
                        400,
                        "RESERVA_NAO_PERTENCE_AO_CLIENTE",
                        "A reserva informada nao pertence ao cliente selecionado.",
                        CriarMotivo(
                            MotivoBloqueioOperacional.ReservaNaoPertenceAoCliente,
                            "RESERVA_NAO_PERTENCE_AO_CLIENTE",
                            "A reserva informada nao pertence ao cliente selecionado."));
                }

                if (reserva.TurmaAula?.EstabelecimentoId != request.OperationalContext.ActiveEstabelecimentoId)
                {
                    return Rejeitado(
                        400,
                        "RESERVA_FORA_DO_CONTEXTO",
                        "A reserva informada nao pertence a unidade ativa da sessao.",
                        CriarMotivo(
                            MotivoBloqueioOperacional.ReservaForaDoContexto,
                            "RESERVA_FORA_DO_CONTEXTO",
                            "A reserva informada nao pertence a unidade ativa da sessao."));
                }

                if (request.TurmaAulaId.HasValue && reserva.TurmaAulaId != request.TurmaAulaId.Value)
                {
                    return Rejeitado(
                        400,
                        "RESERVA_NAO_PERTENCE_A_TURMA",
                        "A reserva informada nao pertence a turma selecionada.",
                        CriarMotivo(
                            MotivoBloqueioOperacional.ReservaNaoPertenceATurma,
                            "RESERVA_NAO_PERTENCE_A_TURMA",
                            "A reserva informada nao pertence a turma selecionada."));
                }
            }

            var elegibilidade = await _alunoElegibilidadeService.AvaliarAsync(
                new AlunoElegibilidadeContextoAvaliacaoDto
                {
                    ClienteAcademiaId = request.ClienteAcademiaId,
                    OperationalContext = request.OperationalContext,
                    Operacao = turma == null ? AlunoOperacaoTipo.CheckinLivre : AlunoOperacaoTipo.CheckinAula,
                    TurmaAulaId = turma?.Id,
                    DataReferencia = turma?.DataAula,
                    PermiteCheckinModalidade = turma?.Modalidade?.PermiteCheckin
                },
                cancellationToken);

            var origemSugerida = string.IsNullOrWhiteSpace(request.Origem)
                ? (turma == null ? "Manual" : "Aula")
                : request.Origem.Trim();

            if (!elegibilidade.Permitido)
            {
                return Bloqueado(
                    elegibilidade.Codigo ?? "CHECKIN_BLOQUEADO",
                    elegibilidade.Mensagem,
                    origemSugerida,
                    elegibilidade,
                    elegibilidade.MotivosBloqueio,
                    reserva?.Id);
            }

            if (turma == null)
            {
                return Liberado(origemSugerida, elegibilidade, null);
            }

            reserva ??= await _unitOfWork.ReservaAulaRepository.BuscarReservaAtivaPorTurmaEClienteAsync(
                turma.Id,
                request.ClienteAcademiaId);

            if (reserva == null)
            {
                return Pendente(
                    "ALUNO_SEM_RESERVA_ATIVA",
                    "Aluno sem reserva ativa para esta turma.",
                    origemSugerida,
                    elegibilidade,
                    CriarMotivo(
                        MotivoBloqueioOperacional.AlunoSemReservaAtiva,
                        "ALUNO_SEM_RESERVA_ATIVA",
                        "Aluno sem reserva ativa para esta turma.",
                        bloqueante: false));
            }

            if (string.Equals(reserva.Status, "ListaEspera", StringComparison.OrdinalIgnoreCase))
            {
                return Pendente(
                    "ALUNO_EM_LISTA_ESPERA",
                    "Aluno em lista de espera para esta turma.",
                    origemSugerida,
                    elegibilidade,
                    CriarMotivo(
                        MotivoBloqueioOperacional.AlunoEmListaEspera,
                        "ALUNO_EM_LISTA_ESPERA",
                        "Aluno em lista de espera para esta turma.",
                        bloqueante: false),
                    reserva.Id);
            }

            return Liberado(origemSugerida, elegibilidade, reserva.Id, atualizarReservaParaPresente: true);
        }

        private static CheckinElegibilidadeResultadoDto Rejeitado(
            int httpStatusCode,
            string codigo,
            string mensagem,
            AlunoMotivoBloqueioDto motivo)
        {
            return new CheckinElegibilidadeResultadoDto
            {
                PermiteRegistrar = false,
                HttpStatusCode = httpStatusCode,
                Codigo = codigo,
                Mensagem = mensagem,
                StatusCheckinSugerido = "Bloqueado",
                OrigemSugerida = "Manual",
                Motivos = new[] { motivo }
            };
        }

        private static CheckinElegibilidadeResultadoDto Bloqueado(
            string codigo,
            string mensagem,
            string origemSugerida,
            AlunoElegibilidadeOperacionalDto? elegibilidade,
            IReadOnlyCollection<AlunoMotivoBloqueioDto> motivos,
            long? reservaAulaId = null)
        {
            return new CheckinElegibilidadeResultadoDto
            {
                PermiteRegistrar = false,
                HttpStatusCode = 422,
                Codigo = codigo,
                Mensagem = mensagem,
                StatusCheckinSugerido = "Bloqueado",
                OrigemSugerida = origemSugerida,
                Motivos = motivos,
                ElegibilidadeOperacional = elegibilidade,
                ReservaAulaIdResolvida = reservaAulaId,
                AtualizarReservaParaPresente = false
            };
        }

        private static CheckinElegibilidadeResultadoDto Pendente(
            string codigo,
            string mensagem,
            string origemSugerida,
            AlunoElegibilidadeOperacionalDto elegibilidade,
            AlunoMotivoBloqueioDto motivo,
            long? reservaAulaId = null)
        {
            return new CheckinElegibilidadeResultadoDto
            {
                PermiteRegistrar = true,
                HttpStatusCode = 200,
                Codigo = codigo,
                Mensagem = mensagem,
                StatusCheckinSugerido = "Pendente",
                OrigemSugerida = origemSugerida,
                Motivos = new[] { motivo },
                ElegibilidadeOperacional = elegibilidade,
                ReservaAulaIdResolvida = reservaAulaId,
                AtualizarReservaParaPresente = false
            };
        }

        private static CheckinElegibilidadeResultadoDto Liberado(
            string origemSugerida,
            AlunoElegibilidadeOperacionalDto elegibilidade,
            long? reservaAulaId,
            bool atualizarReservaParaPresente = false)
        {
            return new CheckinElegibilidadeResultadoDto
            {
                PermiteRegistrar = true,
                HttpStatusCode = 200,
                Codigo = null,
                Mensagem = "Aluno elegivel para o check-in.",
                StatusCheckinSugerido = "Liberado",
                OrigemSugerida = origemSugerida,
                Motivos = Array.Empty<AlunoMotivoBloqueioDto>(),
                ElegibilidadeOperacional = elegibilidade,
                ReservaAulaIdResolvida = reservaAulaId,
                AtualizarReservaParaPresente = atualizarReservaParaPresente
            };
        }

        private static AlunoMotivoBloqueioDto CriarMotivo(
            MotivoBloqueioOperacional motivo,
            string codigo,
            string mensagem,
            bool bloqueante = true)
        {
            return new AlunoMotivoBloqueioDto
            {
                Motivo = motivo,
                Codigo = codigo,
                Mensagem = mensagem,
                Bloqueante = bloqueante
            };
        }

        private static void EnsureTurmaNoContextoAtivo(Domain.Entities.TurmaAula turma, int estabelecimentoId)
        {
            if (turma.EstabelecimentoId != estabelecimentoId)
            {
                throw new AuthException(
                    AuthErrorCodes.NoContext,
                    "A turma informada nao pertence a unidade ativa da sessao.");
            }
        }
    }
}
