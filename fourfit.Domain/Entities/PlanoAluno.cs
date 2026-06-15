using fourfit.Domain.Entities.Generics;
using fourfit.Domain.Enumerables;

namespace fourfit.Domain.Entities
{
    public class PlanoAluno
    {
        public long Id { get; set; }
        public long AlunoAcademiaId { get; set; }
        public ClientesAcademia AlunoAcademia { get; set; }
        public long PlanoId { get; set; }
        public PlanosAcademia PlanosAcademia { get; set; }
        public decimal ValorPlano { get; set; }
        public decimal ValorMatricula { get; set; }
        public decimal Desconto { get; set; }
        public DateTime DataInicio { get; set; }
        public DateTime DataVencimento { get; set; }
        public DateTime? DataCancelamento { get; set; }
        public StatusPlanoEnum StatusPlano { get; set; }
        public bool Congelado { get; set; }
        public DateTime? DataCongelamento { get; set; }
        public TipoCobrancaEnum TipoCobranca { get; set; }
        public int DuracaoMeses { get; set; }
        public DateTime DataCriacao { get; set; }
        public DateTime? DataAtualizacao { get; set; }
        public ICollection<HistoricoPlanoAluno>? Historicos { get; set; }

        public void AtualizarDados(
            long alunoAcademiaId,
            long planoId,
            decimal valorPlano,
            decimal valorMatricula,
            decimal desconto,
            DateTime dataInicio,
            DateTime dataVencimento,
            StatusPlanoEnum statusPlano,
            TipoCobrancaEnum tipoCobranca,
            int duracaoMeses)
        {
            AlunoAcademiaId = alunoAcademiaId;
            PlanoId = planoId;
            ValorPlano = valorPlano;
            ValorMatricula = valorMatricula;
            Desconto = desconto;
            DataInicio = dataInicio;
            DataVencimento = dataVencimento;
            StatusPlano = statusPlano;
            TipoCobranca = tipoCobranca;
            DuracaoMeses = duracaoMeses;
            DataAtualizacao = DateTime.Now;
        }

        public void AtualizarStatus(StatusPlanoEnum statusPlano)
        {
            StatusPlano = statusPlano;
            DataAtualizacao = DateTime.Now;

            if (statusPlano is StatusPlanoEnum.Cancelado or StatusPlanoEnum.Expirado)
            {
                DataCancelamento = DateTime.Now;
            }
        }
    }
}
