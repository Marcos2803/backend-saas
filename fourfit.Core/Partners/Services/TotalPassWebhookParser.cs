using System.Text.Json;
using fourfit.Core.Partners.Contracts;
using fourfit.Domain.Enumerables;

namespace fourfit.Core.Partners.Services
{
    public sealed class TotalPassWebhookParser
    {
        public string? TryExtractExternalPlaceId(PartnerWebhookEnvelopeDto envelope)
        {
            var headerPlaceId =
                ReadHeader(envelope, "X-Place-Id") ??
                ReadHeader(envelope, "X-External-Place-Id");

            try
            {
                using var document = JsonDocument.Parse(envelope.Payload);
                var root = document.RootElement;

                return ReadString(root, "placeId") ??
                       ReadString(root, "externalPlaceId") ??
                       ReadNestedString(root, "place", "id") ??
                       ReadNestedString(root, "eventData", "placeId") ??
                       headerPlaceId;
            }
            catch
            {
                return headerPlaceId;
            }
        }

        public PartnerReservationInboundDto? TryParseReservation(PartnerWebhookEnvelopeDto envelope)
        {
            using var document = JsonDocument.Parse(envelope.Payload);
            var root = document.RootElement;

            var eventType =
                NormalizeEventType(envelope.EventType) ??
                NormalizeEventType(ReadString(root, "eventType")) ??
                NormalizeEventType(ReadString(root, "event")) ??
                NormalizeEventType(ReadString(root, "type")) ??
                "unknown";

            var externalReservationId =
                ReadString(root, "reservationId") ??
                ReadString(root, "bookingId") ??
                ReadString(root, "slotId") ??
                ReadString(root, "id");

            var externalOccurrenceId =
                ReadString(root, "occurrenceId") ??
                ReadString(root, "slotOccurrenceId") ??
                ReadNestedString(root, "occurrence", "id");

            var externalEventId =
                ReadString(root, "eventId") ??
                ReadNestedString(root, "eventData", "id") ??
                envelope.ExternalEventId;

            var externalPlaceId =
                TryExtractExternalPlaceId(envelope);

            var email =
                ReadString(root, "email") ??
                ReadNestedString(root, "member", "email") ??
                ReadNestedString(root, "user", "email");

            var documentNumber =
                ReadString(root, "document") ??
                ReadString(root, "cpf") ??
                ReadNestedString(root, "member", "document");

            var externalMemberId =
                ReadString(root, "memberId") ??
                ReadString(root, "customerId") ??
                ReadString(root, "userId") ??
                ReadNestedString(root, "member", "id");

            var externalCheckinId =
                ReadString(root, "checkinId") ??
                ReadString(root, "accessId") ??
                ReadNestedString(root, "checkin", "id");

            var validationToken =
                ReadString(root, "validationToken") ??
                ReadString(root, "token") ??
                ReadNestedString(root, "checkin", "token");

            var rawStatus =
                ReadString(root, "status") ??
                ReadString(root, "action") ??
                eventType;

            var status = NormalizeStatus(rawStatus);
            if (string.IsNullOrWhiteSpace(status))
            {
                return null;
            }

            var occurrenceDate =
                ReadDateTime(root, "startsAt") ??
                ReadDateTime(root, "occurrenceDate") ??
                ReadDateTime(root, "date") ??
                DateTime.UtcNow;

            if (string.IsNullOrWhiteSpace(externalReservationId) &&
                string.IsNullOrWhiteSpace(externalOccurrenceId) &&
                string.IsNullOrWhiteSpace(externalEventId))
            {
                return null;
            }

            return new PartnerReservationInboundDto
            {
                Provider = PartnerProviderType.TotalPass,
                ExternalReservationId = externalReservationId ?? externalOccurrenceId ?? externalEventId ?? Guid.NewGuid().ToString("N"),
                ExternalMemberId = externalMemberId ?? string.Empty,
                ExternalOccurrenceId = externalOccurrenceId ?? externalEventId,
                ExternalPlaceId = externalPlaceId,
                Status = status,
                Email = email,
                Document = documentNumber,
                ExternalCheckinId = externalCheckinId,
                ValidationToken = validationToken,
                OccurrenceDateUtc = occurrenceDate.ToUniversalTime()
            };
        }

        private static string? NormalizeEventType(string? value)
        {
            return string.IsNullOrWhiteSpace(value) ? null : value.Trim();
        }

        private static string? NormalizeStatus(string? value)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                return null;
            }

            var normalized = value.Trim().ToLowerInvariant();

            if (normalized.Contains("cancel"))
            {
                return "Cancelada";
            }

            if (normalized.Contains("wait"))
            {
                return "ListaEspera";
            }

            if (normalized.Contains("no_show") || normalized.Contains("noshow"))
            {
                return "NoShow";
            }

            if (normalized.Contains("present") || normalized.Contains("checkin"))
            {
                return "Presente";
            }

            if (normalized.Contains("confirm") || normalized.Contains("create") || normalized.Contains("book") || normalized.Contains("reserve"))
            {
                return "Reservada";
            }

            return "Reservada";
        }

        private static string? ReadString(JsonElement root, string propertyName)
        {
            return root.TryGetProperty(propertyName, out var property) &&
                   property.ValueKind == JsonValueKind.String
                ? property.GetString()
                : null;
        }

        private static string? ReadNestedString(JsonElement root, string parentName, string childName)
        {
            return root.TryGetProperty(parentName, out var parent) &&
                   parent.ValueKind == JsonValueKind.Object &&
                   parent.TryGetProperty(childName, out var property) &&
                   property.ValueKind == JsonValueKind.String
                ? property.GetString()
                : null;
        }

        private static DateTime? ReadDateTime(JsonElement root, string propertyName)
        {
            if (!root.TryGetProperty(propertyName, out var property) || property.ValueKind != JsonValueKind.String)
            {
                return null;
            }

            return DateTime.TryParse(property.GetString(), out var parsed)
                ? parsed
                : null;
        }

        private static string? ReadHeader(PartnerWebhookEnvelopeDto envelope, string headerName)
        {
            return envelope.Headers.TryGetValue(headerName, out var value) && !string.IsNullOrWhiteSpace(value)
                ? value.Trim()
                : null;
        }
    }
}
