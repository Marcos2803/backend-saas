using fourfit.Domain.Enumerables;

namespace fourfit.Core.Financeiro.Contracts
{
    public class RegistrarRecebimentoCommand
    {
        public long ContaReceberId { get; set; }
        public MetodoPagamentoEnum MetodoPagamento { get; set; }
        public decimal ValorRecebido { get; set; }
        public decimal ValorDescontoAplicado { get; set; }
        public decimal ValorJurosAplicado { get; set; }
        public decimal ValorMultaAplicada { get; set; }
        public DateTime DataRecebimento { get; set; }
        public string? ComprovanteReferencia { get; set; }
        public string? Observacao { get; set; }
    }
}
