using System.Text.Json.Serialization;

namespace GMForce.Emails.Models;

/// <summary>The part of Google's token endpoint response the SMTP login needs.</summary>
internal sealed record GoogleAccessToken(
    [property: JsonPropertyName("access_token")] string AccessToken,
    [property: JsonPropertyName("expires_in")] int ExpiresInSeconds);
