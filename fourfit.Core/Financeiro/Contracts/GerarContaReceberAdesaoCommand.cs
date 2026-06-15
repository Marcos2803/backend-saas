using fourfit.Domain.Enumerables;

namespace fourfit.Core.Financeiro.Contracts
{
    public class GerarContaReceberAdesaoCommand
    {
        public long? ContratoAlunoId { get; set; }
        public long EmpresaId { get; set; }
        public long EstabelecimentoId { get; set; }
        public long ClienteAcademiaId { get; set; }
        public long PlanoAlunoId { get; set; }
        public decimal ValorPlano { get; set; }
        public decimal ValorMatricula { get; set; }
        public decimal ValorDesconto { get; set; }
        public DateTime DataCompetencia { get; set; }
        public DateTime DataVencimento { get; set; }
        public OrigemReceitaEnum OrigemReceita { get; set; } = OrigemReceitaEnum.Interna;
        public string? Observacao { get; set; }
    }
}
