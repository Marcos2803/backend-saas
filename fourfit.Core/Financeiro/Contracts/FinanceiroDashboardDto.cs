namespace fourfit.Core.Financeiro.Contracts
{
    public class FinanceiroDashboardDto
    {
        public decimal FaturamentoBrutoMes { get; set; }
        public decimal ReceitaLiquidaMes { get; set; }
        public decimal TotalRecebidoMes { get; set; }
        public decimal TotalVencidoMes { get; set; }
        public int QuantidadeAlunosInadimplentes { get; set; }
        public int QuantidadeTitulosConciliados { get; set; }
        public int QuantidadeTitulosLegadoSemPonte { get; set; }
        public int QuantidadeRecebimentosConciliados { get; set; }
        public int QuantidadeLinhasParceiro { get; set; }
    }
}
