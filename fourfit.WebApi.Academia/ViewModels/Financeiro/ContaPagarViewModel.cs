namespace fourfit.WebApi.Academia.ViewModels.Financeiro
{
    public class ContaPagarViewModel
    {
        public string Descricao { get; set; } = string.Empty;
        public string CategoriaFinanceira { get; set; } = string.Empty;
        public decimal ValorOriginal { get; set; }
        public DateTime DataCompetencia { get; set; }
        public DateTime DataVencimento { get; set; }
        public string FornecedorNome { get; set; } = string.Empty;
        public string? Observacao { get; set; }
    }
}
