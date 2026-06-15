namespace fourfit.WebApi.Academia.ViewModels.Financeiro
{
    public class RecebimentoViewModel
    {
        public string MetodoPagamento { get; set; } = string.Empty;
        public decimal ValorRecebido { get; set; }
        public decimal ValorDescontoAplicado { get; set; }
        public decimal ValorJurosAplicado { get; set; }
        public decimal ValorMultaAplicada { get; set; }
        public DateTime DataRecebimento { get; set; }
        public string? ComprovanteReferencia { get; set; }
        public string? Observacao { get; set; }
    }
}
