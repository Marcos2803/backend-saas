using fourfit.Domain.Enumerables;

namespace fourfit.Core.Partners.Contracts
{
    public sealed class WellhubEligibilityLookupResultDto
    {
        public bool Success { get; init; }
        public PartnerProviderType Provider { get; init; } = PartnerProviderType.Wellhub;
        public PartnerEnvironmentType Environment { get; init; }
        public string Identifier { get; init; } = string.Empty;
        public bool? Eligible { get; init; }
        public int StatusCode { get; init; }
        public string Message { get; init; } = string.Empty;
        public string? RawPayload { get; init; }
        public bool OfficialDecisionResolved { get; init; }
        public bool? OfficialPermitido { get; init; }
        public string? OfficialCodigo { get; init; }
        public string? OfficialMensagem { get; init; }
        public IReadOnlyCollection<string> OfficialMotivos { get; init; } = Array.Empty<string>();
        public long? OfficialContratoAlunoId { get; init; }
        public long? OfficialMensalidadeContratoBloqueanteId { get; init; }
        public string? OfficialContratoOperacionalFonte { get; init; }
        public string? OfficialFinanceiroOperacionalFonte { get; init; }
        public string? ResolutionStrategy { get; init; }
        public bool? DivergesFromOfficialDecision { get; init; }
        public long? PartnerOperationLogId { get; init; }
        public DateTime CheckedAtUtc { get; init; } = DateTime.UtcNow;
    }
}
