using fourfit.Core.TurmasAula.Contracts;
using fourfit.Domain.Enumerables;

namespace fourfit.Core.Partners.Contracts
{
    public sealed class PartnerOperationDecisionResultDto
    {
        public long? OperationLogId { get; init; }
        public PartnerProviderType Provider { get; init; }
        public PartnerOperationType OperationType { get; init; }
        public PartnerOperationDecisionType DecisionType { get; init; }
        public bool Mutated { get; init; }
        public bool? Permitido { get; init; }
        public int HttpStatusCode { get; init; } = 200;
        public long? ConfigId { get; init; }
        public long? WebhookLogId { get; init; }
        public int? EmpresaId { get; init; }
        public int? EstabelecimentoId { get; init; }
        public long? ClienteAcademiaId { get; init; }
        public long? TurmaAulaId { get; init; }
        public long? ReservaAulaId { get; init; }
        public long? CheckinId { get; init; }
        public string? ExternalMemberId { get; init; }
        public string? ExternalOccurrenceId { get; init; }
        public string? ExternalReservationId { get; init; }
        public string? ExternalCheckinId { get; init; }
        public string? ExternalStatus { get; init; }
        public bool? PartnerEligibilityEligible { get; init; }
        public string? ResolutionStrategy { get; init; }
        public string? Codigo { get; init; }
        public string Mensagem { get; init; } = string.Empty;
        public IReadOnlyCollection<AlunoMotivoBloqueioDto> Motivos { get; init; } =
            Array.Empty<AlunoMotivoBloqueioDto>();
        public AlunoElegibilidadeOperacionalDto? ElegibilidadeOperacional { get; init; }
    }
}
