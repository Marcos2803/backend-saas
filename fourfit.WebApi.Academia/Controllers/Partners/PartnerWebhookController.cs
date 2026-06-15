using fourfit.Core.Partners;
using fourfit.Core.Partners.Contracts;
using fourfit.Domain.Enumerables;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace fourfit.WebApi.Academia.Controllers.Partners
{
    [Route("api/v1/Partners")]
    [ApiController]
    public class PartnerWebhookController : ControllerBase
    {
        private readonly IPartnerWebhookProcessor _partnerWebhookProcessor;

        public PartnerWebhookController(IPartnerWebhookProcessor partnerWebhookProcessor)
        {
            _partnerWebhookProcessor = partnerWebhookProcessor;
        }

        [AllowAnonymous]
        [HttpPost("TotalPass/Webhook")]
        public async Task<IActionResult> TotalPassWebhook([FromBody] object payload)
        {
            try
            {
                await _partnerWebhookProcessor.ProcessAsync(BuildEnvelope(PartnerProviderType.TotalPass, payload));
                return Ok(new { message = "Webhook TotalPass recebido com sucesso." });
            }
            catch (Exception ex)
            {
                return Conflict(new
                {
                    message = "Webhook TotalPass recebido, mas nao foi processado com sucesso.",
                    detail = ex.Message
                });
            }
        }

        [AllowAnonymous]
        [HttpPost("Wellhub/Webhook")]
        public async Task<IActionResult> WellhubWebhook([FromBody] object payload)
        {
            try
            {
                await _partnerWebhookProcessor.ProcessAsync(BuildEnvelope(PartnerProviderType.Wellhub, payload));
                return Ok(new { message = "Webhook Wellhub recebido com sucesso." });
            }
            catch (NotSupportedException ex)
            {
                return StatusCode(StatusCodes.Status501NotImplemented, new
                {
                    message = "Webhook Wellhub recebido, mas o provider ainda nao possui processamento implementado.",
                    detail = ex.Message
                });
            }
            catch (Exception ex)
            {
                return Conflict(new
                {
                    message = "Webhook Wellhub recebido, mas nao foi processado com sucesso.",
                    detail = ex.Message
                });
            }
        }

        private PartnerWebhookEnvelopeDto BuildEnvelope(PartnerProviderType provider, object payload)
        {
            var rawPayload = System.Text.Json.JsonSerializer.Serialize(payload);
            var headers = Request.Headers.ToDictionary(
                x => x.Key,
                x => x.Value.ToString(),
                StringComparer.OrdinalIgnoreCase);

            headers.TryGetValue("X-Event-Type", out var eventType);
            headers.TryGetValue("X-Event-Id", out var externalEventId);
            headers.TryGetValue("X-Idempotency-Key", out var idempotencyKey);

            return new PartnerWebhookEnvelopeDto
            {
                Provider = provider,
                EventType = eventType ?? "unknown",
                ExternalEventId = externalEventId,
                IdempotencyKey = idempotencyKey,
                Payload = rawPayload,
                Headers = headers
            };
        }
    }
}
