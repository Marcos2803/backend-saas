namespace fourfit.WebApi.Academia.ViewModels.Financeiro
{
    public class ContaReceberViewModel
    {
        public long ClienteAcademiaId { get; set; }
        public long? PlanoAlunoId { get; set; }
        public decimal ValorPlano { get; set; }
        public decimal ValorMatricula { get; set; }
        public decimal ValorDesconto { get; set; }
        public DateTime DataCompetencia { get; set; }
        public DateTime DataVencimento { get; set; }
        public string? Observacao { get; set; }
    }
}
