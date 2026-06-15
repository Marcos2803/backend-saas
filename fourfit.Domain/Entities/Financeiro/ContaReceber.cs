using fourfit.Domain.Enumerables;

namespace fourfit.Domain.Entities.Financeiro
{
    public class ContaReceber
    {
        public long Id { get; set; }
        public long EmpresaId { get; set; }
        public long EstabelecimentoId { get; set; }
        public long? ClienteAcademiaId { get; set; }
        public ClientesAcademia? ClienteAcademia { get; set; }
        public long? PlanoAlunoId { get; set; }
        public PlanoAluno? PlanoAluno { get; set; }
        public string Descricao { get; set; } = string.Empty;
        public OrigemReceitaEnum OrigemReceita { get; set; }
        public CategoriaReceitaEnum CategoriaReceita { get; set; }
        public StatusContaReceberEnum StatusContaReceber { get; set; }
        public decimal ValorPlano { get; set; }
        public decimal ValorMatricula { get; set; }
        public decimal ValorBruto { get; set; }
        public decimal ValorDesconto { get; set; }
        public decimal ValorJuros { get; set; }
        public decimal ValorMulta { get; set; }
        public decimal ValorTaxaParceiro { get; set; }
        public decimal ValorLiquido { get; set; }
        public decimal ValorAberto { get; set; }
        public DateTime DataCompetencia { get; set; }
        public DateTime DataVencimento { get; set; }
        public DateTime DataEmissao { get; set; }
        public DateTime? DataCancelamento { get; set; }
        public DateTime? DataBaixa { get; set; }
        public string? ReferenciaExterna { get; set; }
        public string? Observacao { get; set; }
        public DateTime CriadoEm { get; set; }
        public DateTime? AtualizadoEm { get; set; }
        public ICollection<Recebimento>? Recebimentos { get; set; }
    }
}
