

namespace fourfit.Domain.Entities
{
    public class Checkin
    {
        public long Id { get; set; }
        public long ClienteAcademiaId { get; set; }
        public ClientesAcademia? ClienteAcademia { get; set; }
        public int EstabelecimentoId { get; set; }
        public Estabelecimentos? Estabelecimento { get; set; }
        public long? TurmaAulaId { get; set; }
        public TurmaAula? TurmaAula { get; set; }
        public long? ReservaAulaId { get; set; }
        public ReservaAula? ReservaAula { get; set; }
        public DateTime DataHoraCheckin { get; set; }
        public string? Status { get; set; }
        public string? Origem { get; set; }
        public string? Observacao { get; set; }

        public void AtualizarDados(
            long clienteAcademiaId,
            int estabelecimentoId,
            long? turmaAulaId,
            long? reservaAulaId,
            DateTime dataHoraCheckin,
            string? status,
            string? origem,
            string? observacao)
        {
            ClienteAcademiaId = clienteAcademiaId;
            EstabelecimentoId = estabelecimentoId;
            TurmaAulaId = turmaAulaId;
            ReservaAulaId = reservaAulaId;
            DataHoraCheckin = dataHoraCheckin;
            Status = status?.Trim();
            Origem = origem?.Trim();
            Observacao = observacao?.Trim();
        }

        public void AtualizarStatus(string? status, string? observacao = null)
        {
            Status = status?.Trim();
            if (!string.IsNullOrWhiteSpace(observacao))
            {
                Observacao = observacao.Trim();
            }
        }
    }
}
