namespace fourfit.WebApi.Academia.ViewModels.ReservasAula
{
    public class ReservaAulaViewModel
    {
        public long Id { get; set; }
        public long TurmaAulaId { get; set; }
        public long ClienteAcademiaId { get; set; }
        public string? Status { get; set; }
        public DateTime DataReserva { get; set; }
        public string? Observacao { get; set; }
    }
}
