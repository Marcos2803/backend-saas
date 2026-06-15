using fourfit.Domain.Enumerables;

namespace fourfit.Core.Financeiro.Contracts
{
    public class RegistrarReceitaParceiroCommand
    {
        public long EmpresaId { get; set; }
        public long EstabelecimentoId { get; set; }
        public long? ClienteAcademiaId { get; set; }
        public OrigemReceitaEnum OrigemReceita { get; set; }
        public decimal ValorBruto { get; set; }
        public decimal ValorTaxaParceiro { get; set; }
        public decimal ValorLiquido { get; set; }
        public DateTime DataCompetencia { get; set; }
        public string ReferenciaExterna { get; set; } = string.Empty;
        public string? Observacao { get; set; }
    }
}
