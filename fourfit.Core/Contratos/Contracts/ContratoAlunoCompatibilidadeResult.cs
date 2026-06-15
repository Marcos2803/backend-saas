using fourfit.Domain.Enumerables;

namespace fourfit.Core.Contratos.Contracts
{
    public class ContratoAlunoCompatibilidadeResult
    {
        public long ContratoAlunoId { get; set; }
        public long PlanoAlunoId { get; set; }
        public StatusContratoEnum StatusContrato { get; set; }
        public StatusPlanoEnum StatusPlanoCompatibilidade { get; set; }
    }
}
