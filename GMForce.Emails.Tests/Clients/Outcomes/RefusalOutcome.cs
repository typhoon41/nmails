using System.Net;

namespace GMForce.Emails.Tests.Clients.Outcomes;

/// <summary>What the caller learns when Google gives no access token.</summary>
internal sealed record RefusalOutcome(HttpStatusCode? Status, string Reason)
{
    internal static RefusalOutcome Of(HttpRequestException? failure) => new(failure?.StatusCode, failure?.Message ?? string.Empty);
}
