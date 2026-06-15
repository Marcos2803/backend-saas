namespace fourfit.WebApi.Academia.ViewModels.Planos
{
    public class PlanoAlunoViewModel
    {
        public long Id { get; set; }
        public long ClienteAcademiaId { get; set; }
        public string? UserId { get; set; }
        public string? Email { get; set; }
        public int EstabelecimentoId { get; set; }
        public long PlanoId { get; set; }
        public decimal? ValorPlano { get; set; }
        public decimal? ValorMatricula { get; set; }
        public decimal? Desconto { get; set; }
        public DateTime? DataInicio { get; set; }
        public string? StatusPlano { get; set; }
        public bool? Congelado { get; set; }
        public string? MotivoCongelamento { get; set; }
        public string? ObservacaoCongelamento { get; set; }
        public DateTime? DataFimCongelamento { get; set; }
        public string? TipoCobranca { get; set; }
        public int? DuracaoMeses { get; set; }
        public string? Observacao { get; set; }
    }
}
