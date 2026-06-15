namespace fourfit.WebApi.Academia.ViewModels.Financeiro
{
    public class ConfiguracaoFinanceiraViewModel
    {
        public int DiaFechamento { get; set; }
        public int DiaVencimentoPadrao { get; set; }
        public bool GerarMatriculaSeparada { get; set; }
        public bool PermitirDescontoManual { get; set; }
        public string ParceiroReceitaModo { get; set; } = string.Empty;
    }
}
