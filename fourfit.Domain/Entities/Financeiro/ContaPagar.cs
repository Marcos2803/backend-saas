using fourfit.Domain.Enumerables;

namespace fourfit.Domain.Entities.Financeiro
{
    public class ContaPagar
    {
        public long Id { get; set; }
        public long EmpresaId { get; set; }
        public long EstabelecimentoId { get; set; }
        public string Descricao { get; set; } = string.Empty;
        public CategoriaFinanceiraEnum CategoriaFinanceira { get; set; }
        public StatusContaPagarEnum StatusContaPagar { get; set; }
        public decimal ValorOriginal { get; set; }
        public decimal ValorPago { get; set; }
        public DateTime DataCompetencia { get; set; }
        public DateTime DataVencimento { get; set; }
        public DateTime? DataPagamento { get; set; }
        public string FornecedorNome { get; set; } = string.Empty;
        public string? Observacao { get; set; }
        public DateTime CriadoEm { get; set; }
        public DateTime? AtualizadoEm { get; set; }
    }
}
