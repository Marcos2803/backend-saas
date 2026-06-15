namespace fourfit.WebApi.Academia.ViewModels.Checkin
{
    public class CheckinViewModel
    {
        public long Id { get; set; }
        public long ClienteAcademiaId { get; set; }
        public int EstabelecimentoId { get; set; }
        public long? TurmaAulaId { get; set; }
        public long? ReservaAulaId { get; set; }
        public DateTime DataHoraCheckin { get; set; }
        public string? Status { get; set; }
        public string? Origem { get; set; }
        public string? Observacao { get; set; }
    }
}
