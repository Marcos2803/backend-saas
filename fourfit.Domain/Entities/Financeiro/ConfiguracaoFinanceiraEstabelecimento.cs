using fourfit.Domain.Enumerables;

namespace fourfit.Domain.Entities.Financeiro
{
    public class ConfiguracaoFinanceiraEstabelecimento
    {
        public long Id { get; set; }
        public long EmpresaId { get; set; }
        public long EstabelecimentoId { get; set; }
        public int DiaFechamento { get; set; }
        public int DiaVencimentoPadrao { get; set; }
        public bool GerarMatriculaSeparada { get; set; }
        public bool PermitirDescontoManual { get; set; }
        public ParceiroReceitaModoEnum ParceiroReceitaModo { get; set; }
        public DateTime CriadoEm { get; set; }
        public DateTime? AtualizadoEm { get; set; }
    }
}
