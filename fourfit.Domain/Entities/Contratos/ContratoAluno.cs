using fourfit.Domain.Entities.Generics;
using fourfit.Domain.Enumerables;

namespace fourfit.Domain.Entities.Contratos
{
    public class ContratoAluno
    {
        public long Id { get; set; }
        public long ClienteAcademiaId { get; set; }
        public ClientesAcademia ClienteAcademia { get; set; }
        public int EmpresaId { get; set; }
        public int EstabelecimentoId { get; set; }
        public long PlanoId { get; set; }
        public PlanosAcademia Plano { get; set; }
        public long? PlanoAlunoId { get; set; }
        public PlanoAluno? PlanoAlunoCompatibilidade { get; set; }
        public StatusContratoEnum StatusContrato { get; set; }
        public TipoCobrancaEnum TipoCobranca { get; set; }
        public decimal ValorPlano { get; set; }
        public decimal ValorMatricula { get; set; }
        public decimal Desconto { get; set; }
        public DateTime DataInicio { get; set; }
        public DateTime DataFimVigencia { get; set; }
        public DateTime? DataCancelamento { get; set; }
        public int DuracaoMeses { get; set; }
        public DateTime CriadoEm { get; set; }
        public DateTime? AtualizadoEm { get; set; }
        public ICollection<HistoricoContrato>? Historicos { get; set; }
        public ICollection<CongelamentoContrato>? Congelamentos { get; set; }
        public ICollection<MensalidadeContrato>? Mensalidades { get; set; }

        public void AtualizarDados(
            long clienteAcademiaId,
            int empresaId,
            int estabelecimentoId,
            long planoId,
            decimal valorPlano,
            decimal valorMatricula,
            decimal desconto,
            DateTime dataInicio,
            DateTime dataFimVigencia,
            StatusContratoEnum statusContrato,
            TipoCobrancaEnum tipoCobranca,
            int duracaoMeses)
        {
            ClienteAcademiaId = clienteAcademiaId;
            EmpresaId = empresaId;
            EstabelecimentoId = estabelecimentoId;
            PlanoId = planoId;
            ValorPlano = valorPlano;
            ValorMatricula = valorMatricula;
            Desconto = desconto;
            DataInicio = dataInicio;
            DataFimVigencia = dataFimVigencia;
            StatusContrato = statusContrato;
            TipoCobranca = tipoCobranca;
            DuracaoMeses = duracaoMeses;
            AtualizadoEm = DateTime.Now;
        }

        public void VincularPlanoAluno(long planoAlunoId)
        {
            PlanoAlunoId = planoAlunoId;
            AtualizadoEm = DateTime.Now;
        }

        public void AtualizarStatus(StatusContratoEnum statusContrato)
        {
            StatusContrato = statusContrato;
            AtualizadoEm = DateTime.Now;

            if (statusContrato is StatusContratoEnum.Cancelado or StatusContratoEnum.Vencido)
            {
                DataCancelamento ??= DateTime.Now;
                return;
            }

            DataCancelamento = null;
        }
    }
}
