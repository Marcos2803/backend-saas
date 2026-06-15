using fourfit.Domain.Enumerables;

namespace fourfit.Domain.Entities.Financeiro
{
    public class Recebimento
    {
        public long Id { get; set; }
        public long ContaReceberId { get; set; }
        public ContaReceber? ContaReceber { get; set; }
        public MetodoPagamentoEnum MetodoPagamento { get; set; }
        public decimal ValorRecebido { get; set; }
        public decimal ValorDescontoAplicado { get; set; }
        public decimal ValorJurosAplicado { get; set; }
        public decimal ValorMultaAplicada { get; set; }
        public decimal ValorLiquidoRecebido { get; set; }
        public DateTime DataRecebimento { get; set; }
        public string? ComprovanteReferencia { get; set; }
        public string? Observacao { get; set; }
        public DateTime CriadoEm { get; set; }
    }
}
