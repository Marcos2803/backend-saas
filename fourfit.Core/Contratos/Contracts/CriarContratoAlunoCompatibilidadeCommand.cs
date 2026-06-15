using fourfit.Domain.Enumerables;

namespace fourfit.Core.Contratos.Contracts
{
    public class CriarContratoAlunoCompatibilidadeCommand
    {
        public long ClienteAcademiaId { get; set; }
        public int EmpresaId { get; set; }
        public int EstabelecimentoId { get; set; }
        public long PlanoId { get; set; }
        public decimal ValorPlano { get; set; }
        public decimal ValorMatricula { get; set; }
        public decimal Desconto { get; set; }
        public DateTime DataInicio { get; set; }
        public StatusPlanoEnum StatusPlanoCompatibilidade { get; set; }
        public TipoCobrancaEnum TipoCobranca { get; set; }
        public int DuracaoMeses { get; set; }
        public string? Observacao { get; set; }
        public string Origem { get; set; } = "PlanoAlunoController";
        public string? UsuarioResponsavelId { get; set; }
    }
}
