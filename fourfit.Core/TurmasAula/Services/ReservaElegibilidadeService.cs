using fourfit.Core.Auth.Contracts;
using fourfit.Core.Auth.Exceptions;
using fourfit.Core.TurmasAula.Contracts;
using fourfit.Domain.Intefaces;

namespace fourfit.Core.TurmasAula.Services
{
    public sealed class ReservaElegibilidadeService : IReservaElegibilidadeService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IAlunoElegibilidadeService _alunoElegibilidadeService;

        public ReservaElegibilidadeService(
            IUnitOfWork unitOfWork,
            IAlunoElegibilidadeService alunoElegibilidadeService)
        {
            _unitOfWork = unitOfWork;
            _alunoElegibilidadeService = alunoElegibilidadeService;
        }

        public async Task<ReservaElegibilidadeResultadoDto> AvaliarAsync(
            ReservaElegibilidadeAvaliacaoDto request,
            CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(request);

            if (request.ClienteAcademiaId <= 0 || request.TurmaAulaId <= 0)
            {
                return Negado(
                    400,
                    "RESERVA_PARAMETROS_INVALIDOS",
                    "Turma e cliente da academia sao obrigatorios.",
                    CriarMotivo(
                        MotivoBloqueioOperacional.ClienteNaoEncontrado,
                        "RESERVA_PARAMETROS_INVALIDOS",
                        "Turma e cliente da academia sao obrigatorios."));
            }

            var turma = await _unitOfWork.TurmaAulaRepository.BuscarPorIdAsync(request.TurmaAulaId);
            if (turma == null)
            {
                throw new KeyNotFoundException("Turma nao encontrada.");
            }

            EnsureTurmaNoContextoAtivo(turma, request.OperationalContext.ActiveEstabelecimentoId);

            if (!turma.Ativa)
            {
                return Negado(
                    400,
                    "TURMA_INATIVA",
                    "A turma informada esta inativa.",
                    CriarMotivo(
                        MotivoBloqueioOperacional.TurmaInativa,
                        "TURMA_INATIVA",
                        "A turma informada esta inativa."));
            }

            var elegibilidade = await _alunoElegibilidadeService.AvaliarAsync(
                new AlunoElegibilidadeContextoAvaliacaoDto
                {
                    ClienteAcademiaId = request.ClienteAcademiaId,
                    OperationalContext = request.OperationalContext,
                    Operacao = AlunoOperacaoTipo.ReservaAula,
                    TurmaAulaId = turma.Id,
                    DataReferencia = turma.DataAula
                },
                cancellationToken);

            if (!elegibilidade.Permitido)
            {
                return Negado(
                    400,
                    elegibilidade.Codigo ?? "ALUNO_INELEGIVEL",
                    elegibilidade.Mensagem,
                    elegibilidade.MotivosBloqueio,
                    elegibilidade);
            }

            var jaPossuiReservaNoDia = await _unitOfWork.ReservaAulaRepository.ExisteReservaAtivaNoDiaAsync(
                request.ClienteAcademiaId,
                turma.DataAula,
                turma.Id);

            if (jaPossuiReservaNoDia)
            {
                return Negado(
                    409,
                    "RESERVA_CONFLITANTE_NO_DIA",
                    "O aluno ja possui uma aula reservada neste dia.",
                    CriarMotivo(
                        MotivoBloqueioOperacional.ReservaConflitanteNoDia,
                        "RESERVA_CONFLITANTE_NO_DIA",
                        "O aluno ja possui uma aula reservada neste dia."),
                    elegibilidade);
            }

            var jaPossuiCheckinNoDia = await _unitOfWork.CheckinRepository.ExisteCheckinDeAulaNoDiaAsync(
                request.ClienteAcademiaId,
                turma.DataAula,
                turma.Id);

            if (jaPossuiCheckinNoDia)
            {
                return Negado(
                    409,
                    "CHECKIN_CONFLITANTE_NO_DIA",
                    "O aluno ja participou de uma aula neste dia.",
                    CriarMotivo(
                        MotivoBloqueioOperacional.CheckinConflitanteNoDia,
                        "CHECKIN_CONFLITANTE_NO_DIA",
                        "O aluno ja participou de uma aula neste dia."),
                    elegibilidade);
            }

            var existe = await _unitOfWork.ReservaAulaRepository.ExisteReservaAtivaAsync(
                turma.Id,
                request.ClienteAcademiaId,
                request.ReservaAulaIdIgnorada);

            if (existe)
            {
                return Negado(
                    409,
                    "RESERVA_DUPLICADA_TURMA",
                    "Este aluno ja possui reserva ativa para esta turma.",
                    CriarMotivo(
                        MotivoBloqueioOperacional.ReservaDuplicadaTurma,
                        "RESERVA_DUPLICADA_TURMA",
                        "Este aluno ja possui reserva ativa para esta turma."),
                    elegibilidade);
            }

            var ocupacao = await _unitOfWork.ReservaAulaRepository.ContarReservasOcupandoVagaAsync(turma.Id);
            var status = ocupacao >= turma.CapacidadeMaxima
                ? (turma.PermiteListaEspera ? "ListaEspera" : null)
                : "Reservada";

            if (status == null)
            {
                return Negado(
                    409,
                    "TURMA_LOTADA_SEM_LISTA_ESPERA",
                    "A turma esta lotada e nao permite lista de espera.",
                    CriarMotivo(
                        MotivoBloqueioOperacional.TurmaLotadaSemListaEspera,
                        "TURMA_LOTADA_SEM_LISTA_ESPERA",
                        "A turma esta lotada e nao permite lista de espera."),
                    elegibilidade,
                    ocupacao,
                    turma.CapacidadeMaxima,
                    turma.PermiteListaEspera);
            }

            return new ReservaElegibilidadeResultadoDto
            {
                Permitido = true,
                HttpStatusCode = 200,
                Codigo = null,
                Mensagem = status == "ListaEspera"
                    ? "Turma lotada. Cliente adicionado na lista de espera."
                    : "Reserva elegivel para cadastro.",
                Motivos = Array.Empty<AlunoMotivoBloqueioDto>(),
                ElegibilidadeOperacional = elegibilidade,
                StatusReservaSugerido = status,
                OcupacaoAtual = ocupacao,
                CapacidadeMaxima = turma.CapacidadeMaxima,
                PermiteListaEspera = turma.PermiteListaEspera
            };
        }

        private static ReservaElegibilidadeResultadoDto Negado(
            int httpStatusCode,
            string codigo,
            string mensagem,
            AlunoMotivoBloqueioDto motivo,
            AlunoElegibilidadeOperacionalDto? elegibilidade = null,
            int ocupacaoAtual = 0,
            int capacidadeMaxima = 0,
            bool permiteListaEspera = false)
        {
            return Negado(
                httpStatusCode,
                codigo,
                mensagem,
                new[] { motivo },
                elegibilidade,
                ocupacaoAtual,
                capacidadeMaxima,
                permiteListaEspera);
        }

        private static ReservaElegibilidadeResultadoDto Negado(
            int httpStatusCode,
            string codigo,
            string mensagem,
            IReadOnlyCollection<AlunoMotivoBloqueioDto> motivos,
            AlunoElegibilidadeOperacionalDto? elegibilidade = null,
            int ocupacaoAtual = 0,
            int capacidadeMaxima = 0,
            bool permiteListaEspera = false)
        {
            return new ReservaElegibilidadeResultadoDto
            {
                Permitido = false,
                HttpStatusCode = httpStatusCode,
                Codigo = codigo,
                Mensagem = mensagem,
                Motivos = motivos,
                ElegibilidadeOperacional = elegibilidade,
                StatusReservaSugerido = null,
                OcupacaoAtual = ocupacaoAtual,
                CapacidadeMaxima = capacidadeMaxima,
                PermiteListaEspera = permiteListaEspera
            };
        }

        private static AlunoMotivoBloqueioDto CriarMotivo(
            MotivoBloqueioOperacional motivo,
            string codigo,
            string mensagem)
        {
            return new AlunoMotivoBloqueioDto
            {
                Motivo = motivo,
                Codigo = codigo,
                Mensagem = mensagem,
                Bloqueante = true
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
