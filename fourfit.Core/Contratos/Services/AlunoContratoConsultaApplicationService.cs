using fourfit.Core.Contratos.Contracts;
using fourfit.Core.LegacyCompatibility;
using fourfit.Core.TurmasAula;
using fourfit.Core.TurmasAula.Contracts;
using fourfit.Domain.Entities;
using fourfit.Domain.Entities.Contratos;
using fourfit.Domain.Enumerables;
using fourfit.Domain.Intefaces;
using Microsoft.Extensions.Options;

namespace fourfit.Core.Contratos.Services
{
    public sealed class AlunoContratoConsultaApplicationService : IAlunoContratoConsultaApplicationService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IContratoAlunoApplicationService _contratoAlunoApplicationService;
        private readonly IAlunoSelfServiceContextService _alunoSelfServiceContextService;
        private readonly IAlunoElegibilidadeService _alunoElegibilidadeService;
        private readonly IOptionsMonitor<LegacyCompatibilityOptions> _legacyCompatibilityOptions;
        private readonly ILegacyCompatibilityInstrumentation _legacyCompatibilityInstrumentation;

        public AlunoContratoConsultaApplicationService(
            IUnitOfWork unitOfWork,
            IContratoAlunoApplicationService contratoAlunoApplicationService,
            IAlunoSelfServiceContextService alunoSelfServiceContextService,
            IAlunoElegibilidadeService alunoElegibilidadeService,
            IOptionsMonitor<LegacyCompatibilityOptions> legacyCompatibilityOptions,
            ILegacyCompatibilityInstrumentation legacyCompatibilityInstrumentation)
        {
            _unitOfWork = unitOfWork;
            _contratoAlunoApplicationService = contratoAlunoApplicationService;
            _alunoSelfServiceContextService = alunoSelfServiceContextService;
            _alunoElegibilidadeService = alunoElegibilidadeService;
            _legacyCompatibilityOptions = legacyCompatibilityOptions;
            _legacyCompatibilityInstrumentation = legacyCompatibilityInstrumentation;
        }

        public async Task<AlunoMeuContratoDto?> ObterMeuContratoAsync(CancellationToken cancellationToken = default)
        {
            var contexto = await ResolverContextoAlunoAsync(cancellationToken);
            if (contexto.ContratoCanonico != null)
            {
                return MapearMeuContratoCanonico(contexto.ContratoCanonico);
            }

            if (contexto.PlanoAlunoCompatibilidade == null)
            {
                return null;
            }

            return MapearMeuContratoCompatibilidade(contexto.PlanoAlunoCompatibilidade, contexto.Elegibilidade);
        }

        public async Task<IReadOnlyCollection<AlunoMinhaMensalidadeDto>> ObterMinhasMensalidadesAsync(CancellationToken cancellationToken = default)
        {
            var contexto = await ResolverContextoAlunoAsync(cancellationToken);
            if (contexto.ContratoCanonico == null)
            {
                return Array.Empty<AlunoMinhaMensalidadeDto>();
            }

            var mensalidades = (await _unitOfWork.MensalidadeContratoRepository.BuscarPorContratoAsync(contexto.ContratoCanonico.Id))
                .OrderByDescending(x => x.SequenciaCompetencia)
                .ToArray();

            return mensalidades
                .Select(MapearMensalidade)
                .ToArray();
        }

        public async Task<AlunoMinhaElegibilidadeDto> ObterMinhaElegibilidadeAsync(CancellationToken cancellationToken = default)
        {
            var contexto = await ResolverContextoAlunoAsync(cancellationToken);

            return new AlunoMinhaElegibilidadeDto
            {
                Permitido = contexto.Elegibilidade.Permitido,
                Status = contexto.Elegibilidade.Status.ToString(),
                Codigo = contexto.Elegibilidade.Codigo,
                Mensagem = contexto.Elegibilidade.Mensagem,
                ClienteAcademiaId = contexto.Elegibilidade.ClienteAcademiaId,
                ContratoAlunoId = contexto.Elegibilidade.ContratoAlunoId,
                PlanoAlunoId = contexto.Elegibilidade.PlanoAlunoId,
                PlanoNome = contexto.Elegibilidade.PlanoNome,
                StatusContrato = contexto.Elegibilidade.StatusContratoOperacional,
                DataInicioVigencia = contexto.ContratoCanonico?.DataInicio ?? contexto.PlanoAlunoCompatibilidade?.DataInicio,
                DataFimVigencia = contexto.ContratoCanonico?.DataFimVigencia ?? contexto.PlanoAlunoCompatibilidade?.DataVencimento,
                PossuiPendenciaFinanceira = contexto.Elegibilidade.PossuiPendenciaFinanceira,
                MensalidadeContratoBloqueanteId = contexto.Elegibilidade.MensalidadeContratoBloqueanteId,
                DataVencimentoFinanceiro = contexto.Elegibilidade.DataVencimentoFinanceiro,
                ValorAbertoFinanceiro = contexto.Elegibilidade.ValorAbertoFinanceiro,
                ContratoOperacionalFonte = contexto.Elegibilidade.ContratoOperacionalFonte,
                FinanceiroOperacionalFonte = contexto.Elegibilidade.FinanceiroOperacionalFonte,
                AcessoLivre = contexto.Elegibilidade.AcessoLivre,
                LimiteAulasSemana = contexto.Elegibilidade.LimiteAulasSemana,
                UsosSemanaAtual = contexto.Elegibilidade.UsosSemanaAtual,
                InicioSemanaReferencia = contexto.Elegibilidade.InicioSemanaReferencia,
                FimSemanaReferencia = contexto.Elegibilidade.FimSemanaReferencia,
                MotivosBloqueio = contexto.Elegibilidade.MotivosBloqueio
                    .Select(MapearMotivoBloqueio)
                    .ToArray()
            };
        }

        private async Task<AlunoContratoConsultaContexto> ResolverContextoAlunoAsync(CancellationToken cancellationToken)
        {
            var selfServiceContext = await _alunoSelfServiceContextService.ResolveAsync(
                "unit.plans.read",
                cancellationToken);

            var elegibilidade = await _alunoElegibilidadeService.AvaliarAsync(
                selfServiceContext.ClienteAcademia.Id,
                selfServiceContext.OperationalContext,
                AlunoOperacaoTipo.ReservaAula,
                cancellationToken);

            ContratoAluno? contratoCanonico = null;
            if (elegibilidade.ContratoAlunoId.HasValue)
            {
                contratoCanonico = await _unitOfWork.ContratoAlunoRepository.BuscarPorIdAsync(elegibilidade.ContratoAlunoId.Value);
            }

            if (contratoCanonico == null)
            {
                contratoCanonico = await _contratoAlunoApplicationService.ObterContratoVigenteAsync(
                    selfServiceContext.ClienteAcademia.Id,
                    selfServiceContext.OperationalContext.ActiveEmpresaId,
                    selfServiceContext.OperationalContext.ActiveEstabelecimentoId);

                if (contratoCanonico != null)
                {
                    elegibilidade = await _alunoElegibilidadeService.AvaliarAsync(
                        selfServiceContext.ClienteAcademia.Id,
                        selfServiceContext.OperationalContext,
                        AlunoOperacaoTipo.ReservaAula,
                        cancellationToken);
                }
            }

            PlanoAluno? planoAlunoCompatibilidade = null;
            var planoAlunoId = contratoCanonico?.PlanoAlunoId ?? elegibilidade.PlanoAlunoId;
            var fallbackEnabled = _legacyCompatibilityOptions.CurrentValue.AlunoContratoReadFallbackEnabled;
            if (contratoCanonico == null && planoAlunoId.HasValue)
            {
                if (fallbackEnabled)
                {
                    planoAlunoCompatibilidade = await _unitOfWork.PlanoAlunoRepository.BuscarPorIdAsync(planoAlunoId.Value);
                    if (planoAlunoCompatibilidade != null)
                    {
                        _legacyCompatibilityInstrumentation.TrackAlunoContratoFallbackUsed(
                            selfServiceContext.ClienteAcademia.Id,
                            selfServiceContext.OperationalContext.ActiveEmpresaId,
                            selfServiceContext.OperationalContext.ActiveEstabelecimentoId,
                            planoAlunoCompatibilidade.Id,
                            elegibilidade.ContratoOperacionalFonte);
                    }
                }
                else
                {
                    _legacyCompatibilityInstrumentation.TrackAlunoContratoFallbackSuppressed(
                        selfServiceContext.ClienteAcademia.Id,
                        selfServiceContext.OperationalContext.ActiveEmpresaId,
                        selfServiceContext.OperationalContext.ActiveEstabelecimentoId,
                        planoAlunoId);
                }
            }

            return new AlunoContratoConsultaContexto
            {
                SelfService = selfServiceContext,
                Elegibilidade = elegibilidade,
                ContratoCanonico = contratoCanonico,
                PlanoAlunoCompatibilidade = planoAlunoCompatibilidade
            };
        }

        private static AlunoMeuContratoDto MapearMeuContratoCanonico(ContratoAluno contrato)
        {
            return new AlunoMeuContratoDto
            {
                ContratoAlunoId = contrato.Id,
                PlanoAlunoId = contrato.PlanoAlunoId,
                PlanoId = contrato.PlanoId,
                PlanoNome = contrato.Plano?.Nome,
                PlanoDescricao = contrato.Plano?.Descricao,
                StatusContrato = contrato.StatusContrato.ToString(),
                CodigoStatusContrato = ObterCodigoStatusContrato(contrato.StatusContrato),
                TipoCobranca = contrato.TipoCobranca.ToString(),
                DataInicioVigencia = contrato.DataInicio,
                DataFimVigencia = contrato.DataFimVigencia,
                ValorPlano = contrato.ValorPlano,
                ValorMatricula = contrato.ValorMatricula,
                Desconto = contrato.Desconto,
                AcessoLivre = contrato.Plano?.AcessoLivre ?? false,
                LimiteAulasSemana = contrato.Plano?.LimiteAulasSemana ?? 0,
                EmpresaId = contrato.EmpresaId,
                EstabelecimentoId = contrato.EstabelecimentoId,
                FonteContrato = "ContratoAluno"
            };
        }

        private static AlunoMeuContratoDto MapearMeuContratoCompatibilidade(
            PlanoAluno planoAluno,
            AlunoElegibilidadeOperacionalDto elegibilidade)
        {
            return new AlunoMeuContratoDto
            {
                ContratoAlunoId = null,
                PlanoAlunoId = planoAluno.Id,
                PlanoId = planoAluno.PlanoId,
                PlanoNome = planoAluno.PlanosAcademia?.Nome ?? elegibilidade.PlanoNome,
                PlanoDescricao = planoAluno.PlanosAcademia?.Descricao,
                StatusContrato = elegibilidade.StatusContratoOperacional ?? planoAluno.StatusPlano.ToString(),
                CodigoStatusContrato = ObterCodigoStatusContrato(planoAluno.StatusPlano),
                TipoCobranca = planoAluno.TipoCobranca.ToString(),
                DataInicioVigencia = planoAluno.DataInicio,
                DataFimVigencia = planoAluno.DataVencimento,
                ValorPlano = planoAluno.ValorPlano,
                ValorMatricula = planoAluno.ValorMatricula,
                Desconto = planoAluno.Desconto,
                AcessoLivre = planoAluno.PlanosAcademia?.AcessoLivre ?? false,
                LimiteAulasSemana = planoAluno.PlanosAcademia?.LimiteAulasSemana ?? 0,
                EmpresaId = planoAluno.AlunoAcademia?.EmpresaId ?? 0,
                EstabelecimentoId = planoAluno.AlunoAcademia?.EstabelecimentoId ?? 0,
                FonteContrato = elegibilidade.ContratoOperacionalFonte
            };
        }

        private static AlunoMinhaMensalidadeDto MapearMensalidade(MensalidadeContrato mensalidade)
        {
            var pagamentos = (mensalidade.Pagamentos ?? Array.Empty<PagamentoMensalidade>())
                .OrderByDescending(x => x.DataPagamento)
                .ToArray();

            return new AlunoMinhaMensalidadeDto
            {
                MensalidadeContratoId = mensalidade.Id,
                ContratoAlunoId = mensalidade.ContratoAlunoId,
                SequenciaCompetencia = mensalidade.SequenciaCompetencia,
                Competencia = mensalidade.DataCompetencia,
                DataVencimento = mensalidade.DataVencimento,
                ValorOriginal = mensalidade.ValorBruto,
                ValorLiquido = mensalidade.ValorLiquido,
                ValorRecebido = pagamentos
                    .Where(x => x.StatusPagamento == StatusPagamentoMensalidadeEnum.Confirmado)
                    .Sum(x => x.ValorLiquidoRecebido),
                ValorAberto = mensalidade.ValorAberto,
                StatusMensalidade = mensalidade.StatusMensalidade.ToString(),
                ContaReceberId = mensalidade.ContaReceberId,
                Pagamentos = pagamentos
                    .Select(pagamento => new AlunoPagamentoMensalidadeDto
                    {
                        PagamentoMensalidadeId = pagamento.Id,
                        RecebimentoId = pagamento.RecebimentoId,
                        MetodoPagamento = pagamento.MetodoPagamento.ToString(),
                        StatusPagamento = pagamento.StatusPagamento.ToString(),
                        ValorLiquidoRecebido = pagamento.ValorLiquidoRecebido,
                        DataPagamento = pagamento.DataPagamento
                    })
                    .ToArray()
            };
        }

        private static AlunoMotivoBloqueioAppDto MapearMotivoBloqueio(AlunoMotivoBloqueioDto motivo)
        {
            return new AlunoMotivoBloqueioAppDto
            {
                Motivo = motivo.Motivo,
                Codigo = motivo.Codigo,
                Titulo = ObterTituloMotivo(motivo.Motivo),
                Mensagem = motivo.Mensagem,
                Severidade = motivo.Bloqueante ? "Alta" : "Informativa",
                Bloqueante = motivo.Bloqueante
            };
        }

        private static string ObterCodigoStatusContrato(StatusContratoEnum statusContrato)
        {
            return statusContrato switch
            {
                StatusContratoEnum.Ativo => "CONTRATO_ATIVO",
                StatusContratoEnum.Rascunho => "CONTRATO_RASCUNHO",
                StatusContratoEnum.Suspenso => "CONTRATO_SUSPENSO",
                StatusContratoEnum.Vencido => "CONTRATO_VENCIDO",
                StatusContratoEnum.Cancelado => "CONTRATO_CANCELADO",
                _ => "CONTRATO_DESCONHECIDO"
            };
        }

        private static string ObterCodigoStatusContrato(StatusPlanoEnum statusPlano)
        {
            return statusPlano switch
            {
                StatusPlanoEnum.Ativo => "CONTRATO_ATIVO",
                StatusPlanoEnum.Pendente => "CONTRATO_RASCUNHO",
                StatusPlanoEnum.Inadimplente => "CONTRATO_SUSPENSO",
                StatusPlanoEnum.Expirado => "CONTRATO_VENCIDO",
                StatusPlanoEnum.Cancelado => "CONTRATO_CANCELADO",
                _ => "CONTRATO_DESCONHECIDO"
            };
        }

        private static string ObterTituloMotivo(MotivoBloqueioOperacional motivo)
        {
            return motivo switch
            {
                MotivoBloqueioOperacional.ClienteNaoEncontrado => "Aluno nao encontrado",
                MotivoBloqueioOperacional.ClienteForaDoContexto => "Contexto invalido",
                MotivoBloqueioOperacional.ContratoOperacionalInexistente => "Sem contrato ativo",
                MotivoBloqueioOperacional.ContratoOperacionalVencido => "Contrato vencido",
                MotivoBloqueioOperacional.ContratoOperacionalCongelado => "Contrato congelado",
                MotivoBloqueioOperacional.ContratoOperacionalSuspenso => "Contrato suspenso",
                MotivoBloqueioOperacional.ContratoOperacionalCancelado => "Contrato cancelado",
                MotivoBloqueioOperacional.ContratoOperacionalRascunho => "Contrato pendente",
                MotivoBloqueioOperacional.PendenciaFinanceira => "Pendencia financeira",
                MotivoBloqueioOperacional.ContratoSemAcessoLivre => "Acesso livre indisponivel",
                MotivoBloqueioOperacional.ModalidadeSemCheckin => "Check-in indisponivel",
                MotivoBloqueioOperacional.LimiteSemanalExcedido => "Limite semanal atingido",
                _ => "Bloqueio operacional"
            };
        }

        private sealed class AlunoContratoConsultaContexto
        {
            public AlunoSelfServiceContextDto SelfService { get; init; } = new();
            public AlunoElegibilidadeOperacionalDto Elegibilidade { get; init; } = new();
            public ContratoAluno? ContratoCanonico { get; init; }
            public PlanoAluno? PlanoAlunoCompatibilidade { get; init; }
        }
    }
}
