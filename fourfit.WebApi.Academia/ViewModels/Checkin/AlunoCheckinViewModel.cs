namespace fourfit.WebApi.Academia.ViewModels.Checkin
{
    public class AlunoCheckinViewModel
    {
        public long? TurmaAulaId { get; set; }
        public long? ReservaAulaId { get; set; }
        public string? Origem { get; set; }
        public string? Observacao { get; set; }
    }
}
