using fourfit.Domain.Enumerables;

namespace fourfit.Domain.Entities.Financeiro
{
    public class MovimentoCaixa
    {
        public long Id { get; set; }
        public long EmpresaId { get; set; }
        public long EstabelecimentoId { get; set; }
        public TipoMovimentoCaixaEnum TipoMovimento { get; set; }
        public CategoriaFinanceiraEnum CategoriaFinanceira { get; set; }
        public OrigemReceitaEnum OrigemMovimento { get; set; }
        public long? ContaReceberId { get; set; }
        public ContaReceber? ContaReceber { get; set; }
        public long? ContaPagarId { get; set; }
        public ContaPagar? ContaPagar { get; set; }
        public long? RecebimentoId { get; set; }
        public Recebimento? Recebimento { get; set; }
        public string Descricao { get; set; } = string.Empty;
        public decimal Valor { get; set; }
        public DateTime DataMovimento { get; set; }
        public DateTime Competencia { get; set; }
        public string? Observacao { get; set; }
        public DateTime CriadoEm { get; set; }
    }
}
