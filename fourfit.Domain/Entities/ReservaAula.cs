namespace fourfit.Domain.Entities
{
    public class ReservaAula
    {
        public long Id { get; set; }
        public long TurmaAulaId { get; set; }
        public TurmaAula? TurmaAula { get; set; }
        public long ClienteAcademiaId { get; set; }
        public ClientesAcademia? ClienteAcademia { get; set; }
        public string? Status { get; set; }
        public DateTime DataReserva { get; set; }
        public string? Observacao { get; set; }
        public ICollection<Checkin>? Checkins { get; set; }

        public void AtualizarDados(
            long turmaAulaId,
            long clienteAcademiaId,
            string? status,
            DateTime dataReserva,
            string? observacao)
        {
            TurmaAulaId = turmaAulaId;
            ClienteAcademiaId = clienteAcademiaId;
            Status = status?.Trim();
            DataReserva = dataReserva;
            Observacao = observacao?.Trim();
        }

        public void AtualizarStatus(string? status, string? observacao = null)
        {
            Status = status?.Trim();
            Observacao = observacao?.Trim();
        }
    }
}
