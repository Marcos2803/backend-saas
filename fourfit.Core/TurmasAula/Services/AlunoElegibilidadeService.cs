using fourfit.Core.Auth.Operational;
using fourfit.Core.TurmasAula.Contracts;
using fourfit.Domain.Entities;
using fourfit.Domain.Entities.Contratos;
using fourfit.Domain.Enumerables;
using fourfit.Domain.Intefaces;

namespace fourfit.Core.TurmasAula.Services
{
    public sealed class AlunoElegibilidadeService : IAlunoElegibilidadeService
    {
        private const string FonteContratoCanonica = "ContratoAluno";
        private const string FonteContratoCompatibilidade = "PlanoAlunoCompatibilidade";
        private const string FonteContratoNaoResolvida = "NaoResolvido";
        private const string FonteFinanceiraCanonica = "MensalidadeContrato";
        private const string FonteFinanceiraNaoAplicada = "NaoAplicado";
        private const int ToleranciaPendenciaFinanceiraDias = 0;

        private readonly IUnitOfWork _unitOfWork;

        public AlunoElegibilidadeService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<AlunoElegibilidadeOperacionalDto> AvaliarAsync(
            long clienteAcademiaId,
            OperationalContextSnapshotDto operationalContext,
            AlunoOperacaoTipo operacao,
            CancellationToken cancellationToken = default)
        {
            return await AvaliarAsync(
                new AlunoElegibilidadeContextoAvaliacaoDto
                {
                    ClienteAcademiaId = clienteAcademiaId,
                    OperationalContext = operationalContext,
                    Operacao = operacao
                },
                cancellationToken);
        }

        public async Task<AlunoElegibilidadeOperacionalDto> AvaliarAsync(
            AlunoElegibilidadeContextoAvaliacaoDto request,
            CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(request);

            var clienteAcademiaId = request.ClienteAcademiaId;
            var motivosBloqueio = new List<AlunoMotivoBloqueioDto>();
            ContratoOperacionalResolvido? contratoOperacional = null;
            PendenciaFinanceiraResultado? pendenciaFinanceira = null;
            DateTime? inicioSemana = null;
            DateTime? fimSemana = null;
            int? usosSemanaAtual = null;
            var avaliouFinanceiroCanonico = false;

            var cliente = await _unitOfWork.ClientesAcademiaRepository.BuscarPorIdAsync(clienteAcademiaId);
            if (cliente == null)
            {
                motivosBloqueio.Add(CriarMotivo(
                    MotivoBloqueioOperacional.ClienteNaoEncontrado,
                    "CLIENTE_NAO_ENCONTRADO",
                    "Cliente da academia nao encontrado."));

                return ConstruirResultado(
                    clienteAcademiaId,
                    contratoOperacional,
                    motivosBloqueio,
                    pendenciaFinanceira,
                    avaliouFinanceiroCanonico,
                    inicioSemana,
                    fimSemana,
                    usosSemanaAtual);
            }

            if (cliente.EmpresaId != request.OperationalContext.ActiveEmpresaId ||
                cliente.EstabelecimentoId != request.OperationalContext.ActiveEstabelecimentoId)
            {
                motivosBloqueio.Add(CriarMotivo(
                    MotivoBloqueioOperacional.ClienteForaDoContexto,
                    "CLIENTE_FORA_DO_CONTEXTO",
                    "O cliente informado nao pertence a unidade ativa da sessao."));

                return ConstruirResultado(
                    clienteAcademiaId,
                    contratoOperacional,
                    motivosBloqueio,
                    pendenciaFinanceira,
                    avaliouFinanceiroCanonico,
                    inicioSemana,
                    fimSemana,
                    usosSemanaAtual);
            }

            contratoOperacional = await ResolverContratoOperacionalAsync(request, clienteAcademiaId);
            if (contratoOperacional == null)
            {
                motivosBloqueio.Add(CriarMotivo(
                    MotivoBloqueioOperacional.ContratoOperacionalInexistente,
                    "CONTRATO_OPERACIONAL_INEXISTENTE",
                    "Cliente sem contrato operacional ativo."));

                return ConstruirResultado(
                    clienteAcademiaId,
                    contratoOperacional,
                    motivosBloqueio,
                    pendenciaFinanceira,
                    avaliouFinanceiroCanonico,
                    inicioSemana,
                    fimSemana,
                    usosSemanaAtual);
            }

            var acessoLivre = contratoOperacional.AcessoLivre;
            var limiteAulasSemana = contratoOperacional.LimiteAulasSemana;

            AdicionarBloqueioStatusContrato(contratoOperacional, motivosBloqueio);

            if (contratoOperacional.UsaFonteCanonica &&
                contratoOperacional.ContratoAlunoId.HasValue)
            {
                var congelamentoAtivo = await _unitOfWork.CongelamentoContratoRepository.BuscarAtivoAsync(
                    contratoOperacional.ContratoAlunoId.Value);

                if (congelamentoAtivo != null ||
                    contratoOperacional.PlanoAlunoCompatibilidade?.Congelado == true)
                {
                    motivosBloqueio.Add(CriarMotivo(
                        MotivoBloqueioOperacional.ContratoOperacionalCongelado,
                        "CONTRATO_OPERACIONAL_CONGELADO",
                        "Contrato operacional do aluno esta congelado."));
                }

                if (motivosBloqueio.Count == 0)
                {
                    pendenciaFinanceira = await BuscarPendenciaFinanceiraAsync(contratoOperacional.ContratoAlunoId.Value);
                    avaliouFinanceiroCanonico = true;

                    if (pendenciaFinanceira != null)
                    {
                        motivosBloqueio.Add(CriarMotivo(
                            MotivoBloqueioOperacional.PendenciaFinanceira,
                            "PENDENCIA_FINANCEIRA",
                            "O contrato operacional do aluno possui pendencia financeira em aberto."));
                    }
                }
            }
            else if (contratoOperacional.PlanoAlunoCompatibilidade?.Congelado == true)
            {
                motivosBloqueio.Add(CriarMotivo(
                    MotivoBloqueioOperacional.ContratoOperacionalCongelado,
                    "CONTRATO_OPERACIONAL_CONGELADO",
                    "Contrato operacional do aluno esta congelado."));
            }

            if (motivosBloqueio.Count > 0)
            {
                return ConstruirResultado(
                    clienteAcademiaId,
                    contratoOperacional,
                    motivosBloqueio,
                    pendenciaFinanceira,
                    avaliouFinanceiroCanonico,
                    inicioSemana,
                    fimSemana,
                    usosSemanaAtual,
                    acessoLivre,
                    limiteAulasSemana);
            }

            if (request.Operacao == AlunoOperacaoTipo.CheckinLivre && !acessoLivre)
            {
                motivosBloqueio.Add(CriarMotivo(
                    MotivoBloqueioOperacional.ContratoSemAcessoLivre,
                    "CONTRATO_SEM_ACESSO_LIVRE",
                    "O contrato operacional atual nao permite check-in livre."));
            }

            if (request.Operacao == AlunoOperacaoTipo.CheckinAula &&
                request.PermiteCheckinModalidade.HasValue &&
                !request.PermiteCheckinModalidade.Value)
            {
                motivosBloqueio.Add(CriarMotivo(
                    MotivoBloqueioOperacional.ModalidadeSemCheckin,
                    "MODALIDADE_SEM_CHECKIN",
                    "A modalidade desta turma nao permite check-in."));
            }

            if (request.DataReferencia.HasValue &&
                limiteAulasSemana > 0 &&
                request.Operacao != AlunoOperacaoTipo.CheckinLivre)
            {
                (inicioSemana, fimSemana) = ObterJanelaSemanal(request.DataReferencia.Value);
                usosSemanaAtual = await _unitOfWork.ReservaAulaRepository.ContarReservasOcupandoVagaNaSemanaAsync(
                    clienteAcademiaId,
                    inicioSemana.Value,
                    fimSemana.Value,
                    request.TurmaAulaId);

                if (usosSemanaAtual >= limiteAulasSemana)
                {
                    motivosBloqueio.Add(CriarMotivo(
                        MotivoBloqueioOperacional.LimiteSemanalExcedido,
                        "LIMITE_SEMANAL_EXCEDIDO",
                        "O contrato operacional atual ja atingiu o limite semanal de aulas."));
                }
            }

            return ConstruirResultado(
                clienteAcademiaId,
                contratoOperacional,
                motivosBloqueio,
                pendenciaFinanceira,
                avaliouFinanceiroCanonico,
                inicioSemana,
                fimSemana,
                usosSemanaAtual,
                acessoLivre,
                limiteAulasSemana);
        }

        private static AlunoElegibilidadeOperacionalDto ConstruirResultado(
            long clienteAcademiaId,
            ContratoOperacionalResolvido? contratoOperacional,
            IReadOnlyCollection<AlunoMotivoBloqueioDto> motivosBloqueio,
            PendenciaFinanceiraResultado? pendenciaFinanceira = null,
            bool avaliouFinanceiroCanonico = false,
            DateTime? inicioSemana = null,
            DateTime? fimSemana = null,
            int? usosSemanaAtual = null,
            bool acessoLivre = false,
            int limiteAulasSemana = 0)
        {
            var permitido = motivosBloqueio.Count == 0;
            var codigo = motivosBloqueio.FirstOrDefault()?.Codigo;
            var mensagem = permitido
                ? "Aluno elegivel para a operacao."
                : string.Join(" ", motivosBloqueio
                    .Select(x => x.Mensagem)
                    .Where(x => !string.IsNullOrWhiteSpace(x))
                    .Distinct(StringComparer.OrdinalIgnoreCase));

            return new AlunoElegibilidadeOperacionalDto
            {
                Status = permitido ? AlunoElegibilidadeStatus.Elegivel : AlunoElegibilidadeStatus.Bloqueada,
                Permitido = permitido,
                Codigo = codigo,
                Mensagem = mensagem,
                ClienteAcademiaId = clienteAcademiaId,
                ContratoAlunoId = contratoOperacional?.ContratoAlunoId,
                PlanoAlunoId = contratoOperacional?.PlanoAlunoId,
                PlanoNome = contratoOperacional?.PlanoNome,
                DataVencimento = contratoOperacional?.DataVencimento,
                StatusContratoOperacional = contratoOperacional?.StatusOperacional.ToString(),
                AcessoLivre = acessoLivre,
                LimiteAulasSemana = limiteAulasSemana,
                ContratoOperacionalFonte = contratoOperacional?.FonteContrato ?? FonteContratoNaoResolvida,
                FinanceiroOperacionalFonte = avaliouFinanceiroCanonico
                    ? FonteFinanceiraCanonica
                    : FonteFinanceiraNaoAplicada,
                PossuiPendenciaFinanceira = pendenciaFinanceira != null,
                MensalidadeContratoBloqueanteId = pendenciaFinanceira?.MensalidadeContratoId,
                DataVencimentoFinanceiro = pendenciaFinanceira?.DataVencimento,
                ValorAbertoFinanceiro = pendenciaFinanceira?.ValorAberto,
                ToleranciaPendenciaFinanceiraDias = avaliouFinanceiroCanonico
                    ? ToleranciaPendenciaFinanceiraDias
                    : 0,
                InicioSemanaReferencia = inicioSemana,
                FimSemanaReferencia = fimSemana,
                UsosSemanaAtual = usosSemanaAtual,
                MotivosBloqueio = motivosBloqueio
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

        private static void AdicionarBloqueioStatusContrato(
            ContratoOperacionalResolvido contratoOperacional,
            ICollection<AlunoMotivoBloqueioDto> motivosBloqueio)
        {
            switch (contratoOperacional.StatusOperacional)
            {
                case StatusContratoEnum.Rascunho:
                    motivosBloqueio.Add(CriarMotivo(
                        MotivoBloqueioOperacional.ContratoOperacionalRascunho,
                        "CONTRATO_OPERACIONAL_RASCUNHO",
                        "Contrato operacional do aluno ainda esta em rascunho."));
                    break;

                case StatusContratoEnum.Suspenso:
                    motivosBloqueio.Add(CriarMotivo(
                        MotivoBloqueioOperacional.ContratoOperacionalSuspenso,
                        "CONTRATO_OPERACIONAL_SUSPENSO",
                        "Contrato operacional do aluno esta suspenso."));
                    break;

                case StatusContratoEnum.Cancelado:
                    motivosBloqueio.Add(CriarMotivo(
                        MotivoBloqueioOperacional.ContratoOperacionalCancelado,
                        "CONTRATO_OPERACIONAL_CANCELADO",
                        "Contrato operacional do aluno esta cancelado."));
                    break;

                case StatusContratoEnum.Vencido:
                    motivosBloqueio.Add(CriarMotivo(
                        MotivoBloqueioOperacional.ContratoOperacionalVencido,
                        "CONTRATO_OPERACIONAL_VENCIDO",
                        "Contrato operacional do aluno vencido."));
                    break;
            }
        }

        private async Task<ContratoOperacionalResolvido?> ResolverContratoOperacionalAsync(
            AlunoElegibilidadeContextoAvaliacaoDto request,
            long clienteAcademiaId)
        {
            var contratoResolvido = (await _unitOfWork.ContratoAlunoRepository.BuscarPorClienteAsync(clienteAcademiaId))
                .Where(x =>
                    x.EmpresaId == request.OperationalContext.ActiveEmpresaId &&
                    x.EstabelecimentoId == request.OperationalContext.ActiveEstabelecimentoId)
                .Select(CriarContextoContratoCanonico)
                .OrderBy(x => ObterPrioridadeContrato(x.StatusOperacional))
                .ThenByDescending(ObterDataPrecedenciaContrato)
                .ThenByDescending(x => x.ContratoAlunoId ?? 0)
                .FirstOrDefault();

            if (contratoResolvido != null)
            {
                return contratoResolvido;
            }

            var planoAtual = await _unitOfWork.PlanoAlunoRepository.BuscarPlanoAtualPorClienteAsync(clienteAcademiaId);
            if (planoAtual == null)
            {
                return null;
            }

            return CriarContextoCompatibilidade(planoAtual);
        }

        private static int ObterPrioridadeContrato(StatusContratoEnum statusOperacional)
        {
            return statusOperacional switch
            {
                StatusContratoEnum.Ativo => 0,
                StatusContratoEnum.Suspenso => 1,
                StatusContratoEnum.Vencido => 2,
                StatusContratoEnum.Rascunho => 3,
                StatusContratoEnum.Cancelado => 4,
                _ => 5
            };
        }

        private static DateTime ObterDataPrecedenciaContrato(ContratoOperacionalResolvido contratoOperacional)
        {
            if (contratoOperacional.ContratoAluno == null)
            {
                return DateTime.MinValue;
            }

            var contrato = contratoOperacional.ContratoAluno;

            return contratoOperacional.StatusOperacional switch
            {
                StatusContratoEnum.Vencido => contrato.DataFimVigencia,
                StatusContratoEnum.Cancelado => contrato.DataCancelamento ?? contrato.AtualizadoEm ?? contrato.DataInicio,
                StatusContratoEnum.Suspenso => contrato.AtualizadoEm ?? contrato.DataInicio,
                StatusContratoEnum.Rascunho => contrato.AtualizadoEm ?? contrato.DataInicio,
                _ => contrato.DataInicio
            };
        }

        private static ContratoOperacionalResolvido CriarContextoContratoCanonico(ContratoAluno contratoAluno)
        {
            return new ContratoOperacionalResolvido
            {
                ContratoAluno = contratoAluno,
                PlanoAlunoCompatibilidade = contratoAluno.PlanoAlunoCompatibilidade,
                UsaFonteCanonica = true,
                FonteContrato = FonteContratoCanonica,
                StatusOperacional = ObterStatusOperacional(
                    contratoAluno.StatusContrato,
                    contratoAluno.DataFimVigencia),
                PlanoNome = contratoAluno.Plano?.Nome,
                DataVencimento = contratoAluno.DataFimVigencia,
                AcessoLivre = contratoAluno.Plano?.AcessoLivre ?? false,
                LimiteAulasSemana = contratoAluno.Plano?.LimiteAulasSemana ?? 0
            };
        }

        private static ContratoOperacionalResolvido CriarContextoCompatibilidade(PlanoAluno planoAluno)
        {
            var statusOperacional = planoAluno.DataVencimento.Date < DateTime.Today
                ? StatusContratoEnum.Vencido
                : StatusContratoEnum.Ativo;

            return new ContratoOperacionalResolvido
            {
                PlanoAlunoCompatibilidade = planoAluno,
                UsaFonteCanonica = false,
                FonteContrato = FonteContratoCompatibilidade,
                StatusOperacional = statusOperacional,
                PlanoNome = planoAluno.PlanosAcademia?.Nome,
                DataVencimento = planoAluno.DataVencimento,
                AcessoLivre = planoAluno.PlanosAcademia?.AcessoLivre ?? false,
                LimiteAulasSemana = planoAluno.PlanosAcademia?.LimiteAulasSemana ?? 0
            };
        }

        private async Task<PendenciaFinanceiraResultado?> BuscarPendenciaFinanceiraAsync(long contratoAlunoId)
        {
            var dataReferencia = DateTime.Today;
            var mensalidadeBloqueante = (await _unitOfWork.MensalidadeContratoRepository.BuscarPorContratoAsync(contratoAlunoId))
                .Where(x =>
                    x.StatusMensalidade != StatusMensalidadeContratoEnum.Cancelada &&
                    x.StatusMensalidade != StatusMensalidadeContratoEnum.Estornada &&
                    x.StatusMensalidade != StatusMensalidadeContratoEnum.Recebida &&
                    x.ValorAberto > 0 &&
                    x.DataVencimento.Date.AddDays(ToleranciaPendenciaFinanceiraDias) < dataReferencia)
                .OrderBy(x => x.DataVencimento)
                .ThenBy(x => x.SequenciaCompetencia)
                .FirstOrDefault();

            if (mensalidadeBloqueante == null)
            {
                return null;
            }

            return new PendenciaFinanceiraResultado
            {
                MensalidadeContratoId = mensalidadeBloqueante.Id,
                DataVencimento = mensalidadeBloqueante.DataVencimento,
                ValorAberto = mensalidadeBloqueante.ValorAberto
            };
        }

        private static StatusContratoEnum ObterStatusOperacional(
            StatusContratoEnum statusContrato,
            DateTime dataFimVigencia)
        {
            if (statusContrato == StatusContratoEnum.Ativo &&
                dataFimVigencia.Date < DateTime.Today)
            {
                return StatusContratoEnum.Vencido;
            }

            return statusContrato;
        }

        private static (DateTime inicioSemana, DateTime fimSemana) ObterJanelaSemanal(DateTime referencia)
        {
            var data = referencia.Date;
            var deslocamento = (7 + (data.DayOfWeek - DayOfWeek.Monday)) % 7;
            var inicioSemana = data.AddDays(-deslocamento);
            var fimSemana = inicioSemana.AddDays(6);
            return (inicioSemana, fimSemana);
        }

        private sealed class ContratoOperacionalResolvido
        {
            public ContratoAluno? ContratoAluno { get; init; }
            public PlanoAluno? PlanoAlunoCompatibilidade { get; init; }
            public bool UsaFonteCanonica { get; init; }
            public string FonteContrato { get; init; } = FonteContratoCompatibilidade;
            public StatusContratoEnum StatusOperacional { get; init; }
            public long? ContratoAlunoId => ContratoAluno?.Id;
            public long? PlanoAlunoId => PlanoAlunoCompatibilidade?.Id ?? ContratoAluno?.PlanoAlunoId;
            public string? PlanoNome { get; init; }
            public DateTime? DataVencimento { get; init; }
            public bool AcessoLivre { get; init; }
            public int LimiteAulasSemana { get; init; }
        }

        private sealed class PendenciaFinanceiraResultado
        {
            public long MensalidadeContratoId { get; init; }
            public DateTime DataVencimento { get; init; }
            public decimal ValorAberto { get; init; }
        }
    }
}
