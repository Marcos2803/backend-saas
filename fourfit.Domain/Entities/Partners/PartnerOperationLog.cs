using fourfit.Domain.Enumerables;

namespace fourfit.Domain.Entities.Partners
{
    public class PartnerOperationLog
    {
        public long Id { get; set; }
        public PartnerProviderType Provider { get; set; }
        public long? ConfigId { get; set; }
        public long? WebhookLogId { get; set; }
        public int? EmpresaId { get; set; }
        public int? EstabelecimentoId { get; set; }
        public PartnerOperationType OperationType { get; set; }
        public PartnerOperationDecisionType DecisionType { get; set; }
        public long? ClienteAcademiaId { get; set; }
        public long? TurmaAulaId { get; set; }
        public long? ReservaAulaId { get; set; }
        public long? CheckinId { get; set; }
        public string? ExternalMemberId { get; set; }
        public string? ExternalOccurrenceId { get; set; }
        public string? ExternalReservationId { get; set; }
        public string? ExternalCheckinId { get; set; }
        public string? ExternalStatus { get; set; }
        public bool? PartnerEligibilityEligible { get; set; }
        public string? ResolutionStrategy { get; set; }
        public string? Codigo { get; set; }
        public string? Mensagem { get; set; }
        public string? MotivosSnapshot { get; set; }
        public long? ContratoAlunoId { get; set; }
        public long? MensalidadeContratoBloqueanteId { get; set; }
        public string? ContratoOperacionalFonte { get; set; }
        public string? FinanceiroOperacionalFonte { get; set; }
        public DateTime CreatedAt { get; set; }

        public void AtualizarDecisao(
            PartnerOperationDecisionType decisionType,
            string? codigo,
            string? mensagem,
            string? motivosSnapshot,
            long? contratoAlunoId,
            long? mensalidadeContratoBloqueanteId,
            string? contratoOperacionalFonte,
            string? financeiroOperacionalFonte)
        {
            DecisionType = decisionType;
            Codigo = codigo?.Trim();
            Mensagem = mensagem?.Trim();
            MotivosSnapshot = motivosSnapshot;
            ContratoAlunoId = contratoAlunoId;
            MensalidadeContratoBloqueanteId = mensalidadeContratoBloqueanteId;
            ContratoOperacionalFonte = contratoOperacionalFonte?.Trim();
            FinanceiroOperacionalFonte = financeiroOperacionalFonte?.Trim();
        }

        public void VincularContexto(
            long? configId,
            int? empresaId,
            int? estabelecimentoId)
        {
            ConfigId = configId;
            EmpresaId = empresaId;
            EstabelecimentoId = estabelecimentoId;
        }

        public void VincularRecursosInternos(
            long? clienteAcademiaId,
            long? turmaAulaId,
            long? reservaAulaId,
            long? checkinId)
        {
            ClienteAcademiaId = clienteAcademiaId;
            TurmaAulaId = turmaAulaId;
            ReservaAulaId = reservaAulaId;
            CheckinId = checkinId;
        }

        public void VincularRecursosExternos(
            string? externalMemberId,
            string? externalOccurrenceId,
            string? externalReservationId,
            string? externalCheckinId,
            string? externalStatus)
        {
            ExternalMemberId = externalMemberId?.Trim();
            ExternalOccurrenceId = externalOccurrenceId?.Trim();
            ExternalReservationId = externalReservationId?.Trim();
            ExternalCheckinId = externalCheckinId?.Trim();
            ExternalStatus = externalStatus?.Trim();
        }
    }
}
