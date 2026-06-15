using fourfit.Core.Partners.Contracts;
using fourfit.Domain.Entities.Partners;
using fourfit.Domain.Enumerables;
using fourfit.Domain.Intefaces;

namespace fourfit.Core.Partners.Services
{
    public sealed class PartnerWebhookProcessor : IPartnerWebhookProcessor
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly TotalPassWebhookParser _totalPassWebhookParser;
        private readonly IPartnerOperationalDecisionService _partnerOperationalDecisionService;

        public PartnerWebhookProcessor(
            IUnitOfWork unitOfWork,
            TotalPassWebhookParser totalPassWebhookParser,
            IPartnerOperationalDecisionService partnerOperationalDecisionService)
        {
            _unitOfWork = unitOfWork;
            _totalPassWebhookParser = totalPassWebhookParser;
            _partnerOperationalDecisionService = partnerOperationalDecisionService;
        }

        public async Task ProcessAsync(PartnerWebhookEnvelopeDto envelope)
        {
            if (!string.IsNullOrWhiteSpace(envelope.IdempotencyKey))
            {
                var existing =
                    await _unitOfWork.PartnerWebhookLogRepository.BuscarPorIdempotencyKeyAsync(
                        envelope.IdempotencyKey,
                        envelope.Provider);

                if (existing != null)
                {
                    await RegistrarIdempotenciaAsync(envelope, existing);
                    await _unitOfWork.CommitAsync();
                    return;
                }
            }

            var entity = new PartnerWebhookLog
            {
                Provider = envelope.Provider,
                EventType = envelope.EventType,
                ExternalEventId = envelope.ExternalEventId,
                IdempotencyKey = envelope.IdempotencyKey,
                Payload = envelope.Payload,
                Processed = false,
                CreatedAt = DateTime.UtcNow
            };

            await _unitOfWork.PartnerWebhookLogRepository.Cadastrar(entity);
            try
            {
                await DispatchAsync(envelope, entity);
                entity.MarcarProcessado();
            }
            catch (Exception ex)
            {
                entity.MarcarFalha(ex.Message);
                await RegistrarFalhaTecnicaAsync(envelope, entity, ex.Message);
                await _unitOfWork.PartnerWebhookLogRepository.Atualizar(entity);
                await _unitOfWork.CommitAsync();
                throw;
            }

            await _unitOfWork.PartnerWebhookLogRepository.Atualizar(entity);
            await _unitOfWork.CommitAsync();
        }

        public async Task ReprocessAsync(long webhookLogId)
        {
            var webhookLog = await _unitOfWork.PartnerWebhookLogRepository.BuscarPorIdAsync(webhookLogId);
            if (webhookLog == null)
            {
                throw new InvalidOperationException("Webhook nao encontrado para reprocessamento.");
            }

            var envelope = new PartnerWebhookEnvelopeDto
            {
                Provider = webhookLog.Provider,
                EventType = webhookLog.EventType ?? "unknown",
                ExternalEventId = webhookLog.ExternalEventId,
                IdempotencyKey = null,
                Payload = webhookLog.Payload ?? "{}",
                Headers = new Dictionary<string, string>()
            };

            try
            {
                await DispatchAsync(envelope, webhookLog);
                webhookLog.MarcarProcessado();
            }
            catch (Exception ex)
            {
                webhookLog.MarcarFalha(ex.Message);
                await RegistrarFalhaTecnicaAsync(envelope, webhookLog, ex.Message);
                await _unitOfWork.PartnerWebhookLogRepository.Atualizar(webhookLog);
                await _unitOfWork.CommitAsync();
                throw;
            }

            await _unitOfWork.PartnerWebhookLogRepository.Atualizar(webhookLog);
            await _unitOfWork.CommitAsync();
        }

        private async Task DispatchAsync(PartnerWebhookEnvelopeDto envelope, PartnerWebhookLog webhookLog)
        {
            if (envelope.Provider == PartnerProviderType.TotalPass)
            {
                await ProcessTotalPassReservationAsync(envelope, webhookLog);
                return;
            }

            throw new NotSupportedException(
                $"O provider {envelope.Provider} ainda nao possui processamento de webhook implementado.");
        }

        private async Task ProcessTotalPassReservationAsync(
            PartnerWebhookEnvelopeDto envelope,
            PartnerWebhookLog webhookLog)
        {
            await TryBindWebhookContextPreParseAsync(envelope, webhookLog);

            var inboundReservation = _totalPassWebhookParser.TryParseReservation(envelope);
            if (inboundReservation == null)
            {
                throw new InvalidOperationException(
                    "O webhook TotalPass nao pode ser interpretado em um evento de reserva processavel.");
            }

            await TryBindWebhookContextEarlyAsync(inboundReservation, webhookLog);

            var classMapping =
                !string.IsNullOrWhiteSpace(inboundReservation.ExternalOccurrenceId)
                    ? await _unitOfWork.PartnerClassMappingRepository.BuscarPorExternalOccurrenceAsync(
                        inboundReservation.ExternalOccurrenceId,
                        PartnerProviderType.TotalPass)
                    : null;

            classMapping ??=
                !string.IsNullOrWhiteSpace(envelope.ExternalEventId)
                    ? await _unitOfWork.PartnerClassMappingRepository.BuscarPorExternalEventAsync(
                        envelope.ExternalEventId,
                        PartnerProviderType.TotalPass)
                    : null;

            if (classMapping == null)
            {
                throw new InvalidOperationException(
                    "Nao foi possivel localizar a turma interna vinculada ao evento externo do parceiro.");
            }

            var turma = await _unitOfWork.TurmaAulaRepository.BuscarPorIdAsync(classMapping.TurmaAulaId);
            if (turma == null)
            {
                throw new InvalidOperationException("Turma interna nao encontrada para o mapping do parceiro.");
            }

            var partnerConfig =
                await _unitOfWork.PartnerIntegrationConfigRepository.BuscarAtivaPorEstabelecimentoAsync(
                    turma.EstabelecimentoId,
                    PartnerProviderType.TotalPass);

            partnerConfig ??=
                await _unitOfWork.PartnerIntegrationConfigRepository.BuscarPorEstabelecimentoAsync(
                    turma.EstabelecimentoId,
                    PartnerProviderType.TotalPass);

            webhookLog.VincularContexto(
                partnerConfig?.Id ?? webhookLog.ConfigId,
                turma.EstabelecimentoId);

            ValidateWebhookSecret(envelope, partnerConfig);

            if (partnerConfig == null)
            {
                throw new InvalidOperationException(
                    "Nao existe configuracao do TotalPass para a unidade da turma sincronizada.");
            }

            await _partnerOperationalDecisionService.ProcessTotalPassReservationAsync(
                partnerConfig,
                turma,
                inboundReservation,
                webhookLog);
        }

        private async Task TryBindWebhookContextEarlyAsync(
            PartnerReservationInboundDto inboundReservation,
            PartnerWebhookLog webhookLog)
        {
            if (webhookLog.ConfigId.HasValue && webhookLog.EstabelecimentoId.HasValue)
            {
                return;
            }

            if (string.IsNullOrWhiteSpace(inboundReservation.ExternalPlaceId))
            {
                return;
            }

            var config =
                await _unitOfWork.PartnerIntegrationConfigRepository.BuscarAtivaPorExternalPlaceAsync(
                    inboundReservation.ExternalPlaceId,
                    PartnerProviderType.TotalPass);

            if (config == null)
            {
                return;
            }

            webhookLog.VincularContexto(config.Id, config.EstabelecimentoId);
        }

        private async Task TryBindWebhookContextPreParseAsync(
            PartnerWebhookEnvelopeDto envelope,
            PartnerWebhookLog webhookLog)
        {
            if (webhookLog.ConfigId.HasValue && webhookLog.EstabelecimentoId.HasValue)
            {
                return;
            }

            var externalPlaceId = _totalPassWebhookParser.TryExtractExternalPlaceId(envelope);
            if (string.IsNullOrWhiteSpace(externalPlaceId))
            {
                return;
            }

            var config =
                await _unitOfWork.PartnerIntegrationConfigRepository.BuscarAtivaPorExternalPlaceAsync(
                    externalPlaceId,
                    PartnerProviderType.TotalPass);

            if (config == null)
            {
                return;
            }

            webhookLog.VincularContexto(config.Id, config.EstabelecimentoId);
        }

        private async Task RegistrarIdempotenciaAsync(
            PartnerWebhookEnvelopeDto envelope,
            PartnerWebhookLog existingWebhook)
        {
            var inboundReservation = envelope.Provider == PartnerProviderType.TotalPass
                ? _totalPassWebhookParser.TryParseReservation(envelope)
                : null;
            var config = existingWebhook.ConfigId.HasValue
                ? await _unitOfWork.PartnerIntegrationConfigRepository.BuscarPorIdAsync(existingWebhook.ConfigId.Value)
                : null;

            var log = new PartnerOperationLog
            {
                Provider = envelope.Provider,
                OperationType = ResolveOperationType(inboundReservation?.Status),
                CreatedAt = DateTime.UtcNow
            };

            log.VincularContexto(
                existingWebhook.ConfigId,
                config?.EmpresaId,
                existingWebhook.EstabelecimentoId);
            log.WebhookLogId = existingWebhook.Id;
            log.VincularRecursosExternos(
                inboundReservation?.ExternalMemberId,
                inboundReservation?.ExternalOccurrenceId,
                inboundReservation?.ExternalReservationId,
                inboundReservation?.ExternalCheckinId,
                inboundReservation?.Status);
            log.ResolutionStrategy = "WebhookIdempotencyKey";
            log.AtualizarDecisao(
                PartnerOperationDecisionType.IgnoredIdempotent,
                "PARTNER_WEBHOOK_IDEMPOTENTE",
                "O webhook do parceiro foi ignorado por idempotencia.",
                "[]",
                null,
                null,
                null,
                null);

            await _unitOfWork.PartnerOperationLogRepository.Cadastrar(log);
        }

        private async Task RegistrarFalhaTecnicaAsync(
            PartnerWebhookEnvelopeDto envelope,
            PartnerWebhookLog webhookLog,
            string mensagem)
        {
            var inboundReservation = envelope.Provider == PartnerProviderType.TotalPass
                ? _totalPassWebhookParser.TryParseReservation(envelope)
                : null;
            var config = webhookLog.ConfigId.HasValue
                ? await _unitOfWork.PartnerIntegrationConfigRepository.BuscarPorIdAsync(webhookLog.ConfigId.Value)
                : null;

            var log = new PartnerOperationLog
            {
                Provider = envelope.Provider,
                OperationType = ResolveOperationType(inboundReservation?.Status),
                CreatedAt = DateTime.UtcNow,
                ResolutionStrategy = "TechnicalFailure"
            };

            log.VincularContexto(
                webhookLog.ConfigId,
                config?.EmpresaId,
                webhookLog.EstabelecimentoId);
            log.WebhookLogId = webhookLog.Id;
            log.VincularRecursosExternos(
                inboundReservation?.ExternalMemberId,
                inboundReservation?.ExternalOccurrenceId,
                inboundReservation?.ExternalReservationId,
                inboundReservation?.ExternalCheckinId,
                inboundReservation?.Status);
            log.AtualizarDecisao(
                PartnerOperationDecisionType.TechnicalFailure,
                "PARTNER_TECHNICAL_FAILURE",
                mensagem,
                "[]",
                null,
                null,
                null,
                null);

            await _unitOfWork.PartnerOperationLogRepository.Cadastrar(log);
        }

        private static void ValidateWebhookSecret(
            PartnerWebhookEnvelopeDto envelope,
            PartnerIntegrationConfig? config)
        {
            if (config == null || string.IsNullOrWhiteSpace(config.WebhookSecret))
            {
                return;
            }

            envelope.Headers.TryGetValue("X-Webhook-Secret", out var incomingSecret);
            incomingSecret ??= envelope.Headers.TryGetValue("X-Partner-Secret", out var partnerSecret)
                ? partnerSecret
                : null;

            if (string.IsNullOrWhiteSpace(incomingSecret) ||
                !string.Equals(incomingSecret.Trim(), config.WebhookSecret.Trim(), StringComparison.Ordinal))
            {
                throw new InvalidOperationException("Webhook do parceiro rejeitado por segredo invalido.");
            }
        }

        private static PartnerOperationType ResolveOperationType(string? status)
        {
            if (string.Equals(status, "Presente", StringComparison.OrdinalIgnoreCase))
            {
                return PartnerOperationType.Checkin;
            }

            if (string.Equals(status, "Cancelada", StringComparison.OrdinalIgnoreCase))
            {
                return PartnerOperationType.ReservationCancellation;
            }

            if (string.Equals(status, "NoShow", StringComparison.OrdinalIgnoreCase))
            {
                return PartnerOperationType.ReservationNoShow;
            }

            return string.IsNullOrWhiteSpace(status)
                ? PartnerOperationType.Unknown
                : PartnerOperationType.Reservation;
        }
    }
}
