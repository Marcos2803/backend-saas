using fourfit.Core.Financeiro.Contracts;
using fourfit.Core.LegacyCompatibility;
using fourfit.Domain.Entities.Contratos;
using fourfit.Domain.Entities.Financeiro;
using fourfit.Domain.Enumerables;
using fourfit.Domain.Intefaces;
using Microsoft.Extensions.Options;

namespace fourfit.Core.Financeiro.Services
{
    public class FinanceiroAdministrativoReadService : IFinanceiroAdministrativoReadService
    {
        private const string TipoConciliacaoContratoConciliado = "ContratoConciliado";
        private const string TipoConciliacaoLegadoSemPonte = "LegadoSemPonte";
        private const string TipoConciliacaoParceiro = "Parceiro";
        private const string TipoConciliacaoDivergente = "Divergente";

        private const string OrigemLinhaContratoCanonico = "ContratoCanonico";
        private const string OrigemLinhaLegadoTransitorio = "LegadoTransitorio";
        private const string OrigemLinhaParceiro = "Parceiro";

        private readonly IUnitOfWork _unitOfWork;
        private readonly IOptionsMonitor<LegacyCompatibilityOptions> _legacyCompatibilityOptions;
        private readonly ILegacyCompatibilityInstrumentation _legacyCompatibilityInstrumentation;

        public FinanceiroAdministrativoReadService(
            IUnitOfWork unitOfWork,
            IOptionsMonitor<LegacyCompatibilityOptions> legacyCompatibilityOptions,
            ILegacyCompatibilityInstrumentation legacyCompatibilityInstrumentation)
        {
            _unitOfWork = unitOfWork;
            _legacyCompatibilityOptions = legacyCompatibilityOptions;
            _legacyCompatibilityInstrumentation = legacyCompatibilityInstrumentation;
        }

        public async Task<FinanceiroDashboardDto> ObterDashboardAsync(long estabelecimentoId, DateTime referencia)
        {
            var inicio = new DateTime(referencia.Year, referencia.Month, 1);
            var fim = inicio.AddMonths(1).AddTicks(-1);

            var contas = (await _unitOfWork.ContaReceberRepository.BuscarPorPeriodoAsync(estabelecimentoId, inicio, fim)).ToList();
            var movimentos = (await _unitOfWork.MovimentoCaixaRepository.BuscarPorPeriodoAsync(estabelecimentoId, inicio, fim)).ToList();
            var vencidas = (await _unitOfWork.ContaReceberRepository.BuscarEmAbertoAsync(estabelecimentoId))
                .Where(x => x.DataVencimento.Date < referencia.Date)
                .ToList();

            var contasContexto = await ConstruirContextoContasAsync(contas);
            var mensalidadesCanonicas = (await _unitOfWork.MensalidadeContratoRepository.BuscarPorPeriodoAsync(estabelecimentoId, inicio, fim)).ToList();
            var pagamentosCanonicos = (await _unitOfWork.PagamentoMensalidadeRepository.BuscarPorPeriodoAsync(estabelecimentoId, inicio, fim)).ToList();

            return new FinanceiroDashboardDto
            {
                FaturamentoBrutoMes = contas.Sum(x => x.ValorBruto),
                ReceitaLiquidaMes = contas.Sum(x => x.ValorLiquido),
                TotalRecebidoMes = movimentos
                    .Where(x => x.TipoMovimento == TipoMovimentoCaixaEnum.Entrada)
                    .Sum(x => x.Valor),
                TotalVencidoMes = vencidas.Sum(x => x.ValorAberto),
                QuantidadeAlunosInadimplentes = vencidas
                    .Where(x => x.ClienteAcademiaId.HasValue)
                    .Select(x => x.ClienteAcademiaId!.Value)
                    .Distinct()
                    .Count(),
                QuantidadeTitulosConciliados = contasContexto.Values.Count(x => x.TipoConciliacao == TipoConciliacaoContratoConciliado),
                QuantidadeTitulosLegadoSemPonte = contasContexto.Values.Count(x => x.TipoConciliacao == TipoConciliacaoLegadoSemPonte),
                QuantidadeRecebimentosConciliados = pagamentosCanonicos.Count(x => x.RecebimentoId.HasValue),
                QuantidadeLinhasParceiro = contas.Count(EhLinhaParceiro)
            };
        }

        public async Task<IReadOnlyCollection<FinanceiroContaReceberDto>> ObterContasReceberAsync(long estabelecimentoId, DateTime inicio, DateTime fim)
        {
            var contas = (await _unitOfWork.ContaReceberRepository.BuscarPorPeriodoAsync(estabelecimentoId, inicio, fim)).ToList();
            var contexto = await ConstruirContextoContasAsync(contas);

            return contas
                .Select(conta => MapearContaReceberDto(conta, contexto[conta.Id]))
                .ToArray();
        }

        public async Task<FinanceiroInadimplenciaResumoDto> ObterInadimplenciaAsync(long estabelecimentoId, DateTime referencia)
        {
            var dataReferencia = referencia.Date;
            var contas = (await _unitOfWork.ContaReceberRepository.BuscarEmAbertoAsync(estabelecimentoId))
                .Where(x => x.DataVencimento.Date < dataReferencia)
                .ToList();

            var contexto = await ConstruirContextoContasAsync(contas);

            return new FinanceiroInadimplenciaResumoDto
            {
                QuantidadeTitulos = contas.Count,
                TotalVencido = contas.Sum(x => x.ValorAberto),
                QuantidadeAlunos = contas
                    .Where(x => x.ClienteAcademiaId.HasValue)
                    .Select(x => x.ClienteAcademiaId!.Value)
                    .Distinct()
                    .Count(),
                Itens = contas
                    .Select(conta => MapearInadimplenciaItemDto(conta, contexto[conta.Id]))
                    .ToArray()
            };
        }

        public async Task<IReadOnlyCollection<FinanceiroMovimentoCaixaDto>> ObterMovimentosCaixaAsync(long estabelecimentoId, DateTime inicio, DateTime fim)
        {
            var movimentos = (await _unitOfWork.MovimentoCaixaRepository.BuscarPorPeriodoAsync(estabelecimentoId, inicio, fim)).ToList();
            if (movimentos.Count == 0)
            {
                return Array.Empty<FinanceiroMovimentoCaixaDto>();
            }

            var contasRelacionadas = (await _unitOfWork.ContaReceberRepository.BuscarPorIdsAsync(
                movimentos.Where(x => x.ContaReceberId.HasValue).Select(x => x.ContaReceberId!.Value)))
                .ToList();
            var contextoContas = await ConstruirContextoContasAsync(contasRelacionadas);
            var pagamentosPorRecebimento = await ConstruirPagamentosPorRecebimentoAsync(
                movimentos.Where(x => x.RecebimentoId.HasValue).Select(x => x.RecebimentoId!.Value));

            return movimentos
                .Select(movimento =>
                {
                    contextoContas.TryGetValue(movimento.ContaReceberId ?? 0, out var contextoConta);
                    pagamentosPorRecebimento.TryGetValue(movimento.RecebimentoId ?? 0, out var pagamento);
                    return MapearMovimentoCaixaDto(movimento, contextoConta, pagamento);
                })
                .ToArray();
        }

        public async Task<FinanceiroContaReceberConciliacaoDetalheDto?> ObterConciliacaoContaReceberAsync(long contaReceberId)
        {
            var conta = await _unitOfWork.ContaReceberRepository.BuscarPorIdAsync(contaReceberId);
            if (conta == null)
            {
                return null;
            }

            var contexto = (await ConstruirContextoContasAsync(new[] { conta }))[conta.Id];
            var recebimentos = (await _unitOfWork.RecebimentoRepository.BuscarPorContaAsync(conta.Id)).ToList();
            var pagamentos = (await _unitOfWork.PagamentoMensalidadeRepository.BuscarPorRecebimentosIdsAsync(
                recebimentos.Select(x => x.Id)))
                .ToList();
            var pagamentosPorRecebimento = pagamentos
                .Where(x => x.RecebimentoId.HasValue)
                .GroupBy(x => x.RecebimentoId!.Value)
                .ToDictionary(x => x.Key, x => x.OrderByDescending(y => y.DataPagamento).First());

            var movimentos = (await _unitOfWork.MovimentoCaixaRepository.BuscarPorContaReceberOuRecebimentosAsync(
                conta.Id,
                recebimentos.Select(x => x.Id)))
                .ToList();

            return new FinanceiroContaReceberConciliacaoDetalheDto
            {
                ContaReceberId = conta.Id,
                Conciliado = contexto.Conciliado,
                TipoConciliacao = contexto.TipoConciliacao,
                OrigemLinha = contexto.OrigemLinha,
                DivergenciaSaldo = contexto.DivergenciaSaldo,
                DivergenciaStatus = contexto.DivergenciaStatus,
                StatusContaReceberLegado = conta.StatusContaReceber.ToString(),
                ValorAbertoLegado = conta.ValorAberto,
                ValorAbertoCanonico = contexto.Mensalidade?.ValorAberto,
                ContaReceber = MapearContaReceberDto(conta, contexto),
                Contrato = MapearContratoReferencia(contexto.Mensalidade?.ContratoAluno),
                Mensalidade = MapearMensalidadeReferencia(contexto.Mensalidade),
                Pagamentos = pagamentos
                    .OrderByDescending(x => x.DataPagamento)
                    .Select(MapearPagamentoReferencia)
                    .ToArray(),
                Recebimentos = recebimentos
                    .OrderByDescending(x => x.DataRecebimento)
                    .Select(MapearRecebimentoReferencia)
                    .ToArray(),
                MovimentosCaixa = movimentos
                    .Select(movimento =>
                    {
                        pagamentosPorRecebimento.TryGetValue(movimento.RecebimentoId ?? 0, out var pagamento);
                        return MapearMovimentoCaixaDto(movimento, contexto, pagamento);
                    })
                    .ToArray()
            };
        }

        private async Task<Dictionary<long, ContaConciliacaoContexto>> ConstruirContextoContasAsync(IEnumerable<ContaReceber> contas)
        {
            var contasList = contas.ToList();
            if (contasList.Count == 0)
            {
                return new Dictionary<long, ContaConciliacaoContexto>();
            }

            var mensalidadesDiretas = (await _unitOfWork.MensalidadeContratoRepository.BuscarPorContasReceberIdsAsync(
                contasList.Select(x => x.Id)))
                .GroupBy(x => x.ContaReceberId!.Value)
                .ToDictionary(x => x.Key, x => x.OrderBy(y => y.SequenciaCompetencia).First());

            var bridgeEnabled = _legacyCompatibilityOptions.CurrentValue.FinanceiroBridgeByPlanoAlunoEnabled;
            var contasSemPonteDireta = contasList
                .Where(x =>
                    !mensalidadesDiretas.ContainsKey(x.Id) &&
                    x.PlanoAlunoId.HasValue &&
                    !EhLinhaParceiro(x))
                .ToList();
            _legacyCompatibilityInstrumentation.TrackFinanceiroBridgeByPlanoAluno(
                bridgeEnabled,
                contasSemPonteDireta.Select(x => x.Id).ToArray());

            var mensalidadesFallbackPorConta = new Dictionary<long, MensalidadeContrato>();
            if (bridgeEnabled && contasSemPonteDireta.Count > 0)
            {
                var contratosPorPlano = (await _unitOfWork.ContratoAlunoRepository.BuscarPorPlanosAlunoIdsAsync(
                    contasSemPonteDireta.Select(x => x.PlanoAlunoId!.Value)))
                    .Where(x => x.PlanoAlunoId.HasValue)
                    .GroupBy(x => x.PlanoAlunoId!.Value)
                    .ToDictionary(x => x.Key, x => x.OrderByDescending(y => y.DataInicio).First());

                var mensalidadesPorContrato = (await _unitOfWork.MensalidadeContratoRepository.BuscarPorContratosAsync(
                    contratosPorPlano.Values.Select(x => x.Id)))
                    .GroupBy(x => x.ContratoAlunoId)
                    .ToDictionary(x => x.Key, x => x.OrderBy(y => y.SequenciaCompetencia).First());

                foreach (var conta in contasSemPonteDireta)
                {
                    if (!conta.PlanoAlunoId.HasValue)
                    {
                        continue;
                    }

                    if (!contratosPorPlano.TryGetValue(conta.PlanoAlunoId.Value, out var contrato))
                    {
                        continue;
                    }

                    if (!mensalidadesPorContrato.TryGetValue(contrato.Id, out var mensalidade))
                    {
                        continue;
                    }

                    mensalidadesFallbackPorConta[conta.Id] = mensalidade;
                }
            }

            return contasList.ToDictionary(
                conta => conta.Id,
                conta =>
                {
                    mensalidadesDiretas.TryGetValue(conta.Id, out var mensalidadeDireta);
                    mensalidadesFallbackPorConta.TryGetValue(conta.Id, out var mensalidadeFallback);
                    return CriarContextoConta(conta, mensalidadeDireta, mensalidadeFallback);
                });
        }

        private async Task<Dictionary<long, PagamentoMensalidade>> ConstruirPagamentosPorRecebimentoAsync(IEnumerable<long> recebimentoIds)
        {
            var pagamentos = await _unitOfWork.PagamentoMensalidadeRepository.BuscarPorRecebimentosIdsAsync(recebimentoIds);

            return pagamentos
                .Where(x => x.RecebimentoId.HasValue)
                .GroupBy(x => x.RecebimentoId!.Value)
                .ToDictionary(x => x.Key, x => x.OrderByDescending(y => y.DataPagamento).First());
        }

        private static ContaConciliacaoContexto CriarContextoConta(
            ContaReceber conta,
            MensalidadeContrato? mensalidadeDireta,
            MensalidadeContrato? mensalidadeFallback)
        {
            if (EhLinhaParceiro(conta))
            {
                return new ContaConciliacaoContexto(
                    mensalidade: null,
                    conciliado: false,
                    tipoConciliacao: TipoConciliacaoParceiro,
                    origemLinha: OrigemLinhaParceiro,
                    divergenciaSaldo: false,
                    divergenciaStatus: false,
                    fonteFinanceiraCanonica: "Parceiro");
            }

            var mensalidade = mensalidadeDireta ?? mensalidadeFallback;
            if (mensalidade == null)
            {
                return new ContaConciliacaoContexto(
                    mensalidade: null,
                    conciliado: false,
                    tipoConciliacao: TipoConciliacaoLegadoSemPonte,
                    origemLinha: OrigemLinhaLegadoTransitorio,
                    divergenciaSaldo: false,
                    divergenciaStatus: false,
                    fonteFinanceiraCanonica: "LegadoSemPonte");
            }

            var ponteDireta = mensalidade.ContaReceberId == conta.Id;
            var divergenciaSaldo = Math.Abs(conta.ValorAberto - mensalidade.ValorAberto) > 0.01m;
            var divergenciaStatus = MapearStatusMensalidade(conta.StatusContaReceber) != mensalidade.StatusMensalidade;
            var conciliado = ponteDireta && !divergenciaSaldo && !divergenciaStatus;

            return new ContaConciliacaoContexto(
                mensalidade: mensalidade,
                conciliado: conciliado,
                tipoConciliacao: conciliado ? TipoConciliacaoContratoConciliado : TipoConciliacaoDivergente,
                origemLinha: OrigemLinhaContratoCanonico,
                divergenciaSaldo: divergenciaSaldo || !ponteDireta,
                divergenciaStatus: divergenciaStatus,
                fonteFinanceiraCanonica: "MensalidadeContrato");
        }

        private static FinanceiroContaReceberDto MapearContaReceberDto(ContaReceber conta, ContaConciliacaoContexto contexto)
        {
            return new FinanceiroContaReceberDto
            {
                Id = conta.Id,
                ClienteAcademiaId = conta.ClienteAcademiaId,
                ClienteNome = conta.ClienteAcademia?.NomeCliente,
                PlanoAlunoId = conta.PlanoAlunoId,
                Descricao = conta.Descricao,
                OrigemReceita = conta.OrigemReceita.ToString(),
                CategoriaReceita = conta.CategoriaReceita.ToString(),
                StatusContaReceber = conta.StatusContaReceber.ToString(),
                ValorBruto = conta.ValorBruto,
                ValorDesconto = conta.ValorDesconto,
                ValorTaxaParceiro = conta.ValorTaxaParceiro,
                ValorLiquido = conta.ValorLiquido,
                ValorAberto = conta.ValorAberto,
                DataCompetencia = conta.DataCompetencia,
                DataVencimento = conta.DataVencimento,
                DataBaixa = conta.DataBaixa,
                ReferenciaExterna = conta.ReferenciaExterna,
                ContratoAlunoId = contexto.Mensalidade?.ContratoAlunoId,
                MensalidadeContratoId = contexto.Mensalidade?.Id,
                StatusMensalidadeCanonica = contexto.Mensalidade?.StatusMensalidade.ToString(),
                FonteFinanceiraCanonica = contexto.FonteFinanceiraCanonica,
                Conciliado = contexto.Conciliado,
                TipoConciliacao = contexto.TipoConciliacao,
                DivergenciaSaldo = contexto.DivergenciaSaldo,
                DivergenciaStatus = contexto.DivergenciaStatus,
                OrigemLinha = contexto.OrigemLinha
            };
        }

        private static FinanceiroInadimplenciaItemDto MapearInadimplenciaItemDto(ContaReceber conta, ContaConciliacaoContexto contexto)
        {
            return new FinanceiroInadimplenciaItemDto
            {
                Id = conta.Id,
                ClienteAcademiaId = conta.ClienteAcademiaId,
                ClienteNome = conta.ClienteAcademia?.NomeCliente,
                Descricao = conta.Descricao,
                ValorAberto = conta.ValorAberto,
                DataVencimento = conta.DataVencimento,
                ContratoAlunoId = contexto.Mensalidade?.ContratoAlunoId,
                MensalidadeContratoId = contexto.Mensalidade?.Id,
                StatusMensalidadeCanonica = contexto.Mensalidade?.StatusMensalidade.ToString(),
                Conciliado = contexto.Conciliado,
                FonteInadimplencia = contexto.FonteFinanceiraCanonica ?? "LegadoSemPonte",
                TipoConciliacao = contexto.TipoConciliacao,
                DivergenciaSaldo = contexto.DivergenciaSaldo,
                DivergenciaStatus = contexto.DivergenciaStatus
            };
        }

        private static FinanceiroMovimentoCaixaDto MapearMovimentoCaixaDto(
            MovimentoCaixa movimento,
            ContaConciliacaoContexto? contextoConta,
            PagamentoMensalidade? pagamento)
        {
            if (EhLinhaParceiro(movimento) || (contextoConta?.TipoConciliacao == TipoConciliacaoParceiro))
            {
                return CriarMovimentoBase(movimento, null, null, null, false, TipoConciliacaoParceiro, OrigemLinhaParceiro);
            }

            if (pagamento != null)
            {
                var tipoConciliacao = contextoConta?.TipoConciliacao == TipoConciliacaoDivergente
                    ? TipoConciliacaoDivergente
                    : TipoConciliacaoContratoConciliado;

                return CriarMovimentoBase(
                    movimento,
                    pagamento.MensalidadeContrato?.ContratoAlunoId,
                    pagamento.MensalidadeContratoId,
                    pagamento.Id,
                    tipoConciliacao == TipoConciliacaoContratoConciliado,
                    tipoConciliacao,
                    OrigemLinhaContratoCanonico,
                    pagamento.StatusPagamento.ToString());
            }

            if (contextoConta != null)
            {
                return CriarMovimentoBase(
                    movimento,
                    contextoConta.Mensalidade?.ContratoAlunoId,
                    contextoConta.Mensalidade?.Id,
                    null,
                    contextoConta.Conciliado,
                    contextoConta.TipoConciliacao,
                    contextoConta.OrigemLinha);
            }

            return CriarMovimentoBase(movimento, null, null, null, false, TipoConciliacaoLegadoSemPonte, OrigemLinhaLegadoTransitorio);
        }

        private static FinanceiroMovimentoCaixaDto CriarMovimentoBase(
            MovimentoCaixa movimento,
            long? contratoAlunoId,
            long? mensalidadeContratoId,
            long? pagamentoMensalidadeId,
            bool conciliado,
            string tipoConciliacao,
            string origemLinha,
            string? statusPagamentoCanonico = null)
        {
            return new FinanceiroMovimentoCaixaDto
            {
                Id = movimento.Id,
                TipoMovimento = movimento.TipoMovimento.ToString(),
                CategoriaFinanceira = movimento.CategoriaFinanceira.ToString(),
                OrigemMovimento = movimento.OrigemMovimento.ToString(),
                ContaReceberId = movimento.ContaReceberId,
                ContaPagarId = movimento.ContaPagarId,
                RecebimentoId = movimento.RecebimentoId,
                Descricao = movimento.Descricao,
                Valor = movimento.Valor,
                DataMovimento = movimento.DataMovimento,
                Competencia = movimento.Competencia,
                Observacao = movimento.Observacao,
                ContratoAlunoId = contratoAlunoId,
                MensalidadeContratoId = mensalidadeContratoId,
                PagamentoMensalidadeId = pagamentoMensalidadeId,
                StatusPagamentoCanonico = statusPagamentoCanonico,
                Conciliado = conciliado,
                TipoConciliacao = tipoConciliacao,
                OrigemLinha = origemLinha
            };
        }

        private static FinanceiroContratoReferenciaDto? MapearContratoReferencia(ContratoAluno? contrato)
        {
            if (contrato == null)
            {
                return null;
            }

            return new FinanceiroContratoReferenciaDto
            {
                Id = contrato.Id,
                ClienteAcademiaId = contrato.ClienteAcademiaId,
                ClienteNome = contrato.ClienteAcademia?.NomeCliente,
                PlanoId = contrato.PlanoId,
                PlanoNome = contrato.Plano?.Descricao,
                StatusContrato = contrato.StatusContrato.ToString(),
                DataInicio = contrato.DataInicio,
                DataFimVigencia = contrato.DataFimVigencia
            };
        }

        private static FinanceiroMensalidadeReferenciaDto? MapearMensalidadeReferencia(MensalidadeContrato? mensalidade)
        {
            if (mensalidade == null)
            {
                return null;
            }

            return new FinanceiroMensalidadeReferenciaDto
            {
                Id = mensalidade.Id,
                SequenciaCompetencia = mensalidade.SequenciaCompetencia,
                StatusMensalidade = mensalidade.StatusMensalidade.ToString(),
                ValorBruto = mensalidade.ValorBruto,
                ValorLiquido = mensalidade.ValorLiquido,
                ValorAberto = mensalidade.ValorAberto,
                DataCompetencia = mensalidade.DataCompetencia,
                DataVencimento = mensalidade.DataVencimento,
                ContaReceberId = mensalidade.ContaReceberId
            };
        }

        private static FinanceiroPagamentoReferenciaDto MapearPagamentoReferencia(PagamentoMensalidade pagamento)
        {
            return new FinanceiroPagamentoReferenciaDto
            {
                Id = pagamento.Id,
                RecebimentoId = pagamento.RecebimentoId,
                MetodoPagamento = pagamento.MetodoPagamento.ToString(),
                StatusPagamento = pagamento.StatusPagamento.ToString(),
                ValorLiquidoRecebido = pagamento.ValorLiquidoRecebido,
                DataPagamento = pagamento.DataPagamento
            };
        }

        private static FinanceiroRecebimentoReferenciaDto MapearRecebimentoReferencia(Recebimento recebimento)
        {
            return new FinanceiroRecebimentoReferenciaDto
            {
                Id = recebimento.Id,
                MetodoPagamento = recebimento.MetodoPagamento.ToString(),
                ValorRecebido = recebimento.ValorRecebido,
                ValorLiquidoRecebido = recebimento.ValorLiquidoRecebido,
                DataRecebimento = recebimento.DataRecebimento
            };
        }

        private static StatusMensalidadeContratoEnum MapearStatusMensalidade(StatusContaReceberEnum statusContaReceber)
        {
            return statusContaReceber switch
            {
                StatusContaReceberEnum.Recebida => StatusMensalidadeContratoEnum.Recebida,
                StatusContaReceberEnum.Parcial => StatusMensalidadeContratoEnum.Parcial,
                StatusContaReceberEnum.Cancelada => StatusMensalidadeContratoEnum.Cancelada,
                StatusContaReceberEnum.Estornada => StatusMensalidadeContratoEnum.Estornada,
                _ => StatusMensalidadeContratoEnum.Aberta
            };
        }

        private static bool EhLinhaParceiro(ContaReceber conta)
        {
            return conta.CategoriaReceita == CategoriaReceitaEnum.Parceiro ||
                   conta.OrigemReceita is OrigemReceitaEnum.Wellhub or OrigemReceitaEnum.TotalPass;
        }

        private static bool EhLinhaParceiro(MovimentoCaixa movimento)
        {
            return movimento.CategoriaFinanceira == CategoriaFinanceiraEnum.ReceitaParceiro ||
                   movimento.OrigemMovimento is OrigemReceitaEnum.Wellhub or OrigemReceitaEnum.TotalPass;
        }

        private sealed class ContaConciliacaoContexto
        {
            public ContaConciliacaoContexto(
                MensalidadeContrato? mensalidade,
                bool conciliado,
                string tipoConciliacao,
                string origemLinha,
                bool divergenciaSaldo,
                bool divergenciaStatus,
                string? fonteFinanceiraCanonica)
            {
                Mensalidade = mensalidade;
                Conciliado = conciliado;
                TipoConciliacao = tipoConciliacao;
                OrigemLinha = origemLinha;
                DivergenciaSaldo = divergenciaSaldo;
                DivergenciaStatus = divergenciaStatus;
                FonteFinanceiraCanonica = fonteFinanceiraCanonica;
            }

            public MensalidadeContrato? Mensalidade { get; }
            public bool Conciliado { get; }
            public string TipoConciliacao { get; }
            public string OrigemLinha { get; }
            public bool DivergenciaSaldo { get; }
            public bool DivergenciaStatus { get; }
            public string? FonteFinanceiraCanonica { get; }
        }
    }
}
