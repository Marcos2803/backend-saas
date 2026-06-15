using fourfit.Domain.Enumerables;

namespace fourfit.Core.Contratos.Contracts
{
    public class AtualizarStatusContratoCompatibilidadeCommand
    {
        public StatusPlanoEnum? StatusPlanoCompatibilidade { get; set; }
        public bool? Congelado { get; set; }
        public DateTime? DataFimCongelamento { get; set; }
        public string? MotivoCongelamento { get; set; }
        public string? ObservacaoCongelamento { get; set; }
        public string? Observacao { get; set; }
        public string Origem { get; set; } = "PlanoAlunoController";
        public string? UsuarioResponsavelId { get; set; }
    }
}
