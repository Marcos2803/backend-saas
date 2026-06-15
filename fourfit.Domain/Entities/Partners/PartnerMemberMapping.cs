using fourfit.Domain.Enumerables;

namespace fourfit.Domain.Entities.Partners
{
    public class PartnerMemberMapping
    {
        public long Id { get; set; }
        public PartnerProviderType Provider { get; set; }
        public string? ExternalMemberId { get; set; }
        public long ClienteAcademiaId { get; set; }
        public string? Email { get; set; }
        public string? Document { get; set; }
        public string? Status { get; set; }
        public DateTime? LastSeenAt { get; set; }

        public void AtualizarDados(
            string? externalMemberId,
            long clienteAcademiaId,
            string? email,
            string? document,
            string? status)
        {
            ExternalMemberId = externalMemberId?.Trim();
            ClienteAcademiaId = clienteAcademiaId;
            Email = email?.Trim();
            Document = document?.Trim();
            Status = status?.Trim();
            LastSeenAt = DateTime.UtcNow;
        }
    }
}
