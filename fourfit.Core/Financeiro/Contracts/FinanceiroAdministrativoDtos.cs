namespace fourfit.Core.Financeiro.Contracts
{
    public class FinanceiroContaReceberDto
    {
        public long Id { get; set; }
        public long? ClienteAcademiaId { get; set; }
        public string? ClienteNome { get; set; }
        public long? PlanoAlunoId { get; set; }
        public string Descricao { get; set; } = string.Empty;
        public string OrigemReceita { get; set; } = string.Empty;
        public string CategoriaReceita { get; set; } = string.Empty;
        public string StatusContaReceber { get; set; } = string.Empty;
        public decimal ValorBruto { get; set; }
        public decimal ValorDesconto { get; set; }
        public decimal ValorTaxaParceiro { get; set; }
        public decimal ValorLiquido { get; set; }
        public decimal ValorAberto { get; set; }
        public DateTime DataCompetencia { get; set; }
        public DateTime DataVencimento { get; set; }
        public DateTime? DataBaixa { get; set; }
        public string? ReferenciaExterna { get; set; }
        public long? ContratoAlunoId { get; set; }
        public long? MensalidadeContratoId { get; set; }
        public string? StatusMensalidadeCanonica { get; set; }
        public string? FonteFinanceiraCanonica { get; set; }
        public bool Conciliado { get; set; }
        public string TipoConciliacao { get; set; } = string.Empty;
        public bool DivergenciaSaldo { get; set; }
        public bool DivergenciaStatus { get; set; }
        public string OrigemLinha { get; set; } = string.Empty;
    }

    public class FinanceiroInadimplenciaItemDto
    {
        public long Id { get; set; }
        public long? ClienteAcademiaId { get; set; }
        public string? ClienteNome { get; set; }
        public string Descricao { get; set; } = string.Empty;
        public decimal ValorAberto { get; set; }
        public DateTime DataVencimento { get; set; }
        public long? ContratoAlunoId { get; set; }
        public long? MensalidadeContratoId { get; set; }
        public string? StatusMensalidadeCanonica { get; set; }
        public bool Conciliado { get; set; }
        public string FonteInadimplencia { get; set; } = string.Empty;
        public string TipoConciliacao { get; set; } = string.Empty;
        public bool DivergenciaSaldo { get; set; }
        public bool DivergenciaStatus { get; set; }
    }

    public class FinanceiroInadimplenciaResumoDto
    {
        public int QuantidadeTitulos { get; set; }
        public decimal TotalVencido { get; set; }
        public int QuantidadeAlunos { get; set; }
        public IReadOnlyCollection<FinanceiroInadimplenciaItemDto> Itens { get; set; } = Array.Empty<FinanceiroInadimplenciaItemDto>();
    }

    public class FinanceiroMovimentoCaixaDto
    {
        public long Id { get; set; }
        public string TipoMovimento { get; set; } = string.Empty;
        public string CategoriaFinanceira { get; set; } = string.Empty;
        public string OrigemMovimento { get; set; } = string.Empty;
        public long? ContaReceberId { get; set; }
        public long? ContaPagarId { get; set; }
        public long? RecebimentoId { get; set; }
        public string Descricao { get; set; } = string.Empty;
        public decimal Valor { get; set; }
        public DateTime DataMovimento { get; set; }
        public DateTime Competencia { get; set; }
        public string? Observacao { get; set; }
        public long? ContratoAlunoId { get; set; }
        public long? MensalidadeContratoId { get; set; }
        public long? PagamentoMensalidadeId { get; set; }
        public string? StatusPagamentoCanonico { get; set; }
        public bool Conciliado { get; set; }
        public string TipoConciliacao { get; set; } = string.Empty;
        public string OrigemLinha { get; set; } = string.Empty;
    }

    public class FinanceiroContaReceberConciliacaoDetalheDto
    {
        public long ContaReceberId { get; set; }
        public bool Conciliado { get; set; }
        public string TipoConciliacao { get; set; } = string.Empty;
        public string OrigemLinha { get; set; } = string.Empty;
        public bool DivergenciaSaldo { get; set; }
        public bool DivergenciaStatus { get; set; }
        public string StatusContaReceberLegado { get; set; } = string.Empty;
        public decimal ValorAbertoLegado { get; set; }
        public decimal? ValorAbertoCanonico { get; set; }
        public FinanceiroContaReceberDto ContaReceber { get; set; } = new();
        public FinanceiroContratoReferenciaDto? Contrato { get; set; }
        public FinanceiroMensalidadeReferenciaDto? Mensalidade { get; set; }
        public IReadOnlyCollection<FinanceiroPagamentoReferenciaDto> Pagamentos { get; set; } = Array.Empty<FinanceiroPagamentoReferenciaDto>();
        public IReadOnlyCollection<FinanceiroRecebimentoReferenciaDto> Recebimentos { get; set; } = Array.Empty<FinanceiroRecebimentoReferenciaDto>();
        public IReadOnlyCollection<FinanceiroMovimentoCaixaDto> MovimentosCaixa { get; set; } = Array.Empty<FinanceiroMovimentoCaixaDto>();
    }

    public class FinanceiroContratoReferenciaDto
    {
        public long Id { get; set; }
        public long ClienteAcademiaId { get; set; }
        public string? ClienteNome { get; set; }
        public long PlanoId { get; set; }
        public string? PlanoNome { get; set; }
        public string StatusContrato { get; set; } = string.Empty;
        public DateTime DataInicio { get; set; }
        public DateTime DataFimVigencia { get; set; }
    }

    public class FinanceiroMensalidadeReferenciaDto
    {
        public long Id { get; set; }
        public int SequenciaCompetencia { get; set; }
        public string StatusMensalidade { get; set; } = string.Empty;
        public decimal ValorBruto { get; set; }
        public decimal ValorLiquido { get; set; }
        public decimal ValorAberto { get; set; }
        public DateTime DataCompetencia { get; set; }
        public DateTime DataVencimento { get; set; }
        public long? ContaReceberId { get; set; }
    }

    public class FinanceiroPagamentoReferenciaDto
    {
        public long Id { get; set; }
        public long? RecebimentoId { get; set; }
        public string MetodoPagamento { get; set; } = string.Empty;
        public string StatusPagamento { get; set; } = string.Empty;
        public decimal ValorLiquidoRecebido { get; set; }
        public DateTime DataPagamento { get; set; }
    }

    public class FinanceiroRecebimentoReferenciaDto
    {
        public long Id { get; set; }
        public string MetodoPagamento { get; set; } = string.Empty;
        public decimal ValorRecebido { get; set; }
        public decimal ValorLiquidoRecebido { get; set; }
        public DateTime DataRecebimento { get; set; }
    }
}
