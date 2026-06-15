using fourfit.Core.Auth.Contracts;
using fourfit.Core.Auth.Exceptions;
using fourfit.Core.TurmasAula.Contracts;
using fourfit.Core.TurmasAula.Exceptions;
using fourfit.Domain.Entities;
using fourfit.Domain.Intefaces;

namespace fourfit.Core.TurmasAula.Services
{
    public sealed class AlunoOperacoesApplicationService : IAlunoOperacoesApplicationService
    {
        private static readonly string[] OrigensValidas = ["Recepcao", "QrCode", "Aula", "OpenGym", "Manual"];

        private readonly IUnitOfWork _unitOfWork;
        private readonly IAlunoSelfServiceContextService _alunoSelfServiceContextService;
        private readonly IReservaElegibilidadeService _reservaElegibilidadeService;
        private readonly ICheckinElegibilidadeService _checkinElegibilidadeService;

        public AlunoOperacoesApplicationService(
            IUnitOfWork unitOfWork,
            IAlunoSelfServiceContextService alunoSelfServiceContextService,
            IReservaElegibilidadeService reservaElegibilidadeService,
            ICheckinElegibilidadeService checkinElegibilidadeService)
        {
            _unitOfWork = unitOfWork;
            _alunoSelfServiceContextService = alunoSelfServiceContextService;
            _reservaElegibilidadeService = reservaElegibilidadeService;
            _checkinElegibilidadeService = checkinElegibilidadeService;
        }

        public async Task<AlunoTurmaDetalheDto> ObterDetalheTurmaAsync(
            long turmaAulaId,
            CancellationToken cancellationToken = default)
        {
            var context = await _alunoSelfServiceContextService.ResolveAsync(
                "unit.turmas.read",
                cancellationToken);

            if (turmaAulaId <= 0)
            {
                throw new InvalidOperationException("Id da turma invalido.");
            }

            var turma = await _unitOfWork.TurmaAulaRepository.BuscarPorIdAsync(turmaAulaId);
            if (turma == null)
            {
                throw new KeyNotFoundException("Turma nao encontrada.");
            }

            EnsureTurmaNoContextoAtivo(turma, context.OperationalContext.ActiveEstabelecimentoId);

            var ocupacao = await _unitOfWork.ReservaAulaRepository.ContarReservasOcupandoVagaAsync(turmaAulaId);
            var reservaAtual = await _unitOfWork.ReservaAulaRepository.BuscarReservaAtivaPorTurmaEClienteAsync(
                turmaAulaId,
                context.ClienteAcademia.Id);

            var elegibilidadeReserva = await _reservaElegibilidadeService.AvaliarAsync(
                new ReservaElegibilidadeAvaliacaoDto
                {
                    ClienteAcademiaId = context.ClienteAcademia.Id,
                    OperationalContext = context.OperationalContext,
                    TurmaAulaId = turma.Id
                },
                cancellationToken);

            var elegibilidadeCheckin = await _checkinElegibilidadeService.AvaliarAsync(
                new CheckinElegibilidadeAvaliacaoDto
                {
                    ClienteAcademiaId = context.ClienteAcademia.Id,
                    OperationalContext = context.OperationalContext,
                    TurmaAulaId = turma.Id,
                    Origem = "Aula"
                },
                cancellationToken);

            return new AlunoTurmaDetalheDto
            {
                Id = turma.Id,
                EstabelecimentoId = turma.EstabelecimentoId,
                EstabelecimentoNomeFantasia = turma.Estabelecimento?.NomeFantasia ?? string.Empty,
                ModalidadeId = turma.ModalidadeId,
                ModalidadeDescricao = turma.Modalidade?.Descricao ?? string.Empty,
                FuncionarioId = turma.FuncionarioId,
                CoachNome = turma.Funcionario?.NomeFuncionario ?? string.Empty,
                Titulo = turma.Titulo ?? string.Empty,
                Descricao = turma.Descricao,
                DataAula = turma.DataAula,
                HoraInicio = turma.HoraInicio,
                HoraFim = turma.HoraFim,
                CapacidadeMaxima = turma.CapacidadeMaxima,
                PermiteListaEspera = turma.PermiteListaEspera,
                Ativa = turma.Ativa,
                VagasOcupadas = ocupacao,
                VagasDisponiveis = Math.Max(turma.CapacidadeMaxima - ocupacao, 0),
                Lotada = ocupacao >= turma.CapacidadeMaxima,
                MinhaReservaId = reservaAtual?.Id,
                MinhaReservaStatus = reservaAtual?.Status,
                ElegivelParaReserva = elegibilidadeReserva.Permitido,
                StatusReservaSugerido = elegibilidadeReserva.StatusReservaSugerido,
                CodigoElegibilidadeReserva = elegibilidadeReserva.Codigo,
                MotivosBloqueioReserva = elegibilidadeReserva.Motivos.Select(x => x.Codigo).ToArray(),
                MensagemElegibilidadeReserva = elegibilidadeReserva.Mensagem,
                ElegivelParaCheckin = elegibilidadeCheckin.PermiteRegistrar &&
                    string.Equals(elegibilidadeCheckin.StatusCheckinSugerido, "Liberado", StringComparison.OrdinalIgnoreCase),
                StatusCheckinSugerido = elegibilidadeCheckin.StatusCheckinSugerido,
                CodigoElegibilidadeCheckin = elegibilidadeCheckin.Codigo,
                MotivosBloqueioCheckin = elegibilidadeCheckin.Motivos.Select(x => x.Codigo).ToArray(),
                MensagemElegibilidadeCheckin = elegibilidadeCheckin.Mensagem
            };
        }

        public async Task<IReadOnlyCollection<AlunoReservaResumoDto>> ListarMinhasReservasAsync(
            CancellationToken cancellationToken = default)
        {
            var context = await _alunoSelfServiceContextService.ResolveAsync(
                "unit.reservas.read",
                cancellationToken);

            var reservas = await _unitOfWork.ReservaAulaRepository.BuscarPorClienteAsync(context.ClienteAcademia.Id);

            return reservas
                .Where(x => x.TurmaAula?.EstabelecimentoId == context.OperationalContext.ActiveEstabelecimentoId)
                .Select(MapReserva)
                .ToArray();
        }

        public async Task<AlunoReservaOperacaoDto> ReservarAsync(
            long turmaAulaId,
            string? observacao,
            CancellationToken cancellationToken = default)
        {
            var context = await _alunoSelfServiceContextService.ResolveAsync(
                "unit.reservas.write",
                cancellationToken);

            if (turmaAulaId <= 0)
            {
                throw new InvalidOperationException("Turma e obrigatoria.");
            }

            var turma = await _unitOfWork.TurmaAulaRepository.BuscarPorIdAsync(turmaAulaId);
            if (turma == null)
            {
                throw new KeyNotFoundException("Turma nao encontrada.");
            }

            EnsureTurmaNoContextoAtivo(turma, context.OperationalContext.ActiveEstabelecimentoId);

            if (!turma.Ativa)
            {
                throw new InvalidOperationException("A turma informada esta inativa.");
            }

            var elegibilidade = await _reservaElegibilidadeService.AvaliarAsync(
                new ReservaElegibilidadeAvaliacaoDto
                {
                    ClienteAcademiaId = context.ClienteAcademia.Id,
                    OperationalContext = context.OperationalContext,
                    TurmaAulaId = turma.Id
                },
                cancellationToken);

            if (!elegibilidade.Permitido)
            {
                throw new OperacaoElegibilidadeException(
                    elegibilidade.HttpStatusCode,
                    elegibilidade.Codigo,
                    elegibilidade.Mensagem,
                    elegibilidade.Motivos);
            }

            var reserva = new ReservaAula();
            reserva.AtualizarDados(
                turma.Id,
                context.ClienteAcademia.Id,
                elegibilidade.StatusReservaSugerido ?? "Reservada",
                DateTime.Now,
                observacao);

            await _unitOfWork.ReservaAulaRepository.Cadastrar(reserva);

            return new AlunoReservaOperacaoDto
            {
                ReservaId = reserva.Id,
                Status = reserva.Status ?? elegibilidade.StatusReservaSugerido ?? "Reservada",
                Message = string.Equals(elegibilidade.StatusReservaSugerido, "ListaEspera", StringComparison.OrdinalIgnoreCase)
                    ? "Turma lotada. Voce foi adicionado a lista de espera."
                    : "Reserva cadastrada com sucesso."
            };
        }

        public async Task<AlunoReservaOperacaoDto> CancelarReservaAsync(
            long reservaId,
            CancellationToken cancellationToken = default)
        {
            var context = await _alunoSelfServiceContextService.ResolveAsync(
                "unit.reservas.write",
                cancellationToken);

            if (reservaId <= 0)
            {
                throw new InvalidOperationException("Id da reserva invalido.");
            }

            var reserva = await _unitOfWork.ReservaAulaRepository.BuscarPorIdAsync(reservaId);
            if (reserva == null)
            {
                throw new KeyNotFoundException("Reserva nao encontrada.");
            }

            EnsureReservaDoAluno(reserva, context.ClienteAcademia.Id, context.OperationalContext.ActiveEstabelecimentoId);

            reserva.AtualizarStatus("Cancelada", reserva.Observacao);
            await _unitOfWork.ReservaAulaRepository.Atualizar(reserva);
            await _unitOfWork.CommitAsync();

            await PromoverListaEsperaAsync(reserva.TurmaAulaId, context.OperationalContext.ActiveEstabelecimentoId);

            return new AlunoReservaOperacaoDto
            {
                ReservaId = reserva.Id,
                Status = reserva.Status ?? "Cancelada",
                Message = "Reserva cancelada com sucesso."
            };
        }

        public async Task<IReadOnlyCollection<AlunoCheckinResumoDto>> ListarMeuHistoricoAsync(
            DateTime? dataInicial,
            CancellationToken cancellationToken = default)
        {
            var context = await _alunoSelfServiceContextService.ResolveAsync(
                "unit.checkin.read",
                cancellationToken);

            var checkins = await _unitOfWork.CheckinRepository.BuscarPorClienteAsync(
                context.ClienteAcademia.Id,
                context.OperationalContext.ActiveEstabelecimentoId,
                dataInicial);

            return checkins.Select(MapCheckin).ToArray();
        }

        public async Task<AlunoCheckinOperacaoDto> RegistrarCheckinAsync(
            long? turmaAulaId,
            long? reservaAulaId,
            string? origem,
            string? observacao,
            CancellationToken cancellationToken = default)
        {
            var context = await _alunoSelfServiceContextService.ResolveAsync(
                "unit.checkin.write",
                cancellationToken);

            var elegibilidade = await _checkinElegibilidadeService.AvaliarAsync(
                new CheckinElegibilidadeAvaliacaoDto
                {
                    ClienteAcademiaId = context.ClienteAcademia.Id,
                    OperationalContext = context.OperationalContext,
                    TurmaAulaId = turmaAulaId,
                    ReservaAulaId = reservaAulaId,
                    Origem = origem
                },
                cancellationToken);

            if (!elegibilidade.PermiteRegistrar)
            {
                throw new OperacaoElegibilidadeException(
                    elegibilidade.HttpStatusCode,
                    elegibilidade.Codigo,
                    elegibilidade.Mensagem,
                    elegibilidade.Motivos);
            }

            var observacaoFinal = observacao;
            var reservaIdFinal = elegibilidade.ReservaAulaIdResolvida;

            if (!string.Equals(elegibilidade.StatusCheckinSugerido, "Liberado", StringComparison.OrdinalIgnoreCase))
            {
                observacaoFinal = string.IsNullOrWhiteSpace(observacaoFinal)
                    ? elegibilidade.Mensagem
                    : observacaoFinal;
            }

            var checkin = new Checkin();
            await _unitOfWork.ExecuteInTransactionAsync(async () =>
            {
                if (elegibilidade.AtualizarReservaParaPresente && elegibilidade.ReservaAulaIdResolvida.HasValue)
                {
                    var reserva = await _unitOfWork.ReservaAulaRepository.BuscarPorIdAsync(elegibilidade.ReservaAulaIdResolvida.Value);
                    if (reserva != null)
                    {
                        EnsureReservaDoAluno(reserva, context.ClienteAcademia.Id, context.OperationalContext.ActiveEstabelecimentoId);
                        reserva.AtualizarStatus("Presente", reserva.Observacao);
                        await _unitOfWork.ReservaAulaRepository.Atualizar(reserva);
                    }
                }

                checkin.AtualizarDados(
                    context.ClienteAcademia.Id,
                    context.OperationalContext.ActiveEstabelecimentoId,
                    turmaAulaId,
                    reservaIdFinal,
                    DateTime.Now,
                    elegibilidade.StatusCheckinSugerido,
                    elegibilidade.OrigemSugerida,
                    observacaoFinal);

                await _unitOfWork.CheckinRepository.Cadastrar(checkin);
            });

            return new AlunoCheckinOperacaoDto
            {
                CheckinId = checkin.Id,
                Status = checkin.Status ?? elegibilidade.StatusCheckinSugerido,
                Message = ObterMensagemCheckin(elegibilidade.StatusCheckinSugerido),
                ClienteNome = context.ClienteAcademia.NomeCliente ?? string.Empty,
                Observacao = checkin.Observacao
            };
        }

        private static AlunoReservaResumoDto MapReserva(ReservaAula reserva)
        {
            return new AlunoReservaResumoDto
            {
                Id = reserva.Id,
                TurmaAulaId = reserva.TurmaAulaId,
                TurmaTitulo = reserva.TurmaAula?.Titulo ?? string.Empty,
                DataAula = reserva.TurmaAula?.DataAula ?? default,
                HoraInicio = reserva.TurmaAula?.HoraInicio.ToString(@"hh\:mm") ?? string.Empty,
                HoraFim = reserva.TurmaAula?.HoraFim.ToString(@"hh\:mm") ?? string.Empty,
                EstabelecimentoNomeFantasia = reserva.TurmaAula?.Estabelecimento?.NomeFantasia ?? string.Empty,
                ModalidadeDescricao = reserva.TurmaAula?.Modalidade?.Descricao ?? string.Empty,
                CoachNome = reserva.TurmaAula?.Funcionario?.NomeFuncionario ?? string.Empty,
                ClienteAcademiaId = reserva.ClienteAcademiaId,
                Status = reserva.Status ?? string.Empty,
                DataReserva = reserva.DataReserva,
                Observacao = reserva.Observacao
            };
        }

        private static AlunoCheckinResumoDto MapCheckin(Checkin checkin)
        {
            return new AlunoCheckinResumoDto
            {
                Id = checkin.Id,
                ClienteAcademiaId = checkin.ClienteAcademiaId,
                EstabelecimentoId = checkin.EstabelecimentoId,
                TurmaAulaId = checkin.TurmaAulaId,
                TurmaTitulo = checkin.TurmaAula?.Titulo,
                ModalidadeDescricao = checkin.TurmaAula?.Modalidade?.Descricao,
                ReservaAulaId = checkin.ReservaAulaId,
                DataHoraCheckin = checkin.DataHoraCheckin,
                Status = checkin.Status ?? string.Empty,
                Origem = checkin.Origem ?? string.Empty,
                Observacao = checkin.Observacao
            };
        }

        private static string ObterMensagemCheckin(string? statusCheckinSugerido)
        {
            return string.Equals(statusCheckinSugerido, "Pendente", StringComparison.OrdinalIgnoreCase)
                ? "Check-in registrado como pendente."
                : "Check-in registrado com sucesso.";
        }

        private async Task PromoverListaEsperaAsync(long turmaAulaId, int estabelecimentoId)
        {
            var turma = await _unitOfWork.TurmaAulaRepository.BuscarPorIdAsync(turmaAulaId);
            if (turma == null || turma.EstabelecimentoId != estabelecimentoId)
            {
                return;
            }

            var ocupacao = await _unitOfWork.ReservaAulaRepository.ContarReservasOcupandoVagaAsync(turmaAulaId);
            if (ocupacao >= turma.CapacidadeMaxima)
            {
                return;
            }

            var espera = await _unitOfWork.ReservaAulaRepository.BuscarPrimeiraListaEsperaAsync(turmaAulaId);
            if (espera == null)
            {
                return;
            }

            espera.AtualizarStatus("Reservada", espera.Observacao);
            await _unitOfWork.ReservaAulaRepository.Atualizar(espera);
            await _unitOfWork.CommitAsync();
        }

        private static void EnsureTurmaNoContextoAtivo(TurmaAula turma, int estabelecimentoId)
        {
            if (turma.EstabelecimentoId != estabelecimentoId)
            {
                throw new AuthException(
                    AuthErrorCodes.NoContext,
                    "A turma informada nao pertence a unidade ativa da sessao.");
            }
        }

        private static void EnsureReservaDoAluno(
            ReservaAula reserva,
            long clienteAcademiaId,
            int estabelecimentoId)
        {
            if (reserva.ClienteAcademiaId != clienteAcademiaId)
            {
                throw new AuthException(
                    AuthErrorCodes.NoContext,
                    "A reserva informada nao pertence ao aluno autenticado.");
            }

            if (reserva.TurmaAula?.EstabelecimentoId != estabelecimentoId)
            {
                throw new AuthException(
                    AuthErrorCodes.NoContext,
                    "A reserva informada nao pertence a unidade ativa da sessao.");
            }
        }
    }
}
