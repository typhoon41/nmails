using System.Net.Http.Json;
using GMForce.Emails.Contracts;
using GMForce.Emails.Models;

namespace GMForce.Emails.Clients;

/// <summary>
/// Gmail access tokens for SMTP (XOAUTH2). Google issues none from a client ID and secret alone, so each one is
/// exchanged for the refresh token the account granted, then reused until a minute before it expires.
/// </summary>
public sealed class GoogleTokenProvider(GoogleOAuthSettings settings, IHttpClientFactory clients, TimeProvider clock) : IOAuthTokenProvider, IDisposable
{
    private static readonly Uri TokenEndpoint = new("https://oauth2.googleapis.com/token");
    private static readonly TimeSpan ExpiryMargin = TimeSpan.FromMinutes(1);

    private readonly GoogleOAuthSettings _settings = settings ?? throw new ArgumentNullException(nameof(settings));
    private readonly IHttpClientFactory _clients = clients ?? throw new ArgumentNullException(nameof(clients));
    private readonly TimeProvider _clock = clock ?? throw new ArgumentNullException(nameof(clock));
    private readonly SemaphoreSlim _refreshing = new(1, 1);
    private string _accessToken = string.Empty;
    private DateTimeOffset _renewAt = DateTimeOffset.MinValue;

    public async Task<string> GetAccessToken(CancellationToken cancellationToken = default)
    {
        await _refreshing.WaitAsync(cancellationToken);
        try
        {
            if (_clock.GetUtcNow() >= _renewAt)
            {
                await Refresh(cancellationToken);
            }

            return _accessToken;
        }
        finally
        {
            _ = _refreshing.Release();
        }
    }

    public void Dispose() => _refreshing.Dispose();

    private async Task Refresh(CancellationToken cancellationToken)
    {
        using var form = new FormUrlEncodedContent(new Dictionary<string, string>
        {
            ["grant_type"] = "refresh_token",
            ["client_id"] = _settings.ClientId,
            ["client_secret"] = _settings.ClientSecret,
            ["refresh_token"] = _settings.RefreshToken
        });
        using var client = _clients.CreateClient(nameof(GoogleTokenProvider));
        using var response = await client.PostAsync(TokenEndpoint, form, cancellationToken);
        if (!response.IsSuccessStatusCode)
        {
            var reason = await response.Content.ReadAsStringAsync(cancellationToken);
            throw new HttpRequestException($"Google refused the refresh token: {reason}", null, response.StatusCode);
        }

        var token = await response.Content.ReadFromJsonAsync<GoogleAccessToken>(cancellationToken)
            ?? throw new HttpRequestException("Google answered the refresh token with an empty body.");
        _accessToken = token.AccessToken;
        _renewAt = _clock.GetUtcNow().AddSeconds(token.ExpiresInSeconds) - ExpiryMargin;
    }
}
