using System.Net;
using GMForce.Emails.Tests.Clients.Sources;
using GMForce.Emails.Tests.Fakes;

namespace GMForce.Emails.Tests.Clients;

internal sealed class GoogleTokenProviderFixture
{
    [Test]
    public async Task ReturnsAccessTokenGoogleGranted()
    {
        using var endpoint = GoogleTokenEndpoint.Granting(Tokens.Valid);
        using var provider = ProviderFor(endpoint, new MovableClock());

        var token = await provider.GetAccessTokenAsync();

        token.ShouldBe(Tokens.Valid);
    }

    [Test]
    public async Task ExchangesRefreshTokenAtGoogle()
    {
        using var endpoint = GoogleTokenEndpoint.Granting(Tokens.Valid);
        using var provider = ProviderFor(endpoint, new MovableClock());

        _ = await provider.GetAccessTokenAsync();

        endpoint.Requests.ShouldBe([GoogleClients.RefreshGrant]);
    }

    [TestCaseSource(typeof(TokenLifetimeSource), nameof(TokenLifetimeSource.Cases))]
    public async Task AsksGoogleOnlyWhenTokenRunsOut(TimeSpan elapsed, int expectedRequests)
    {
        using var endpoint = GoogleTokenEndpoint.Granting(Tokens.Valid);
        var clock = new MovableClock();
        using var provider = ProviderFor(endpoint, clock);
        _ = await provider.GetAccessTokenAsync();
        clock.Advance(elapsed);

        _ = await provider.GetAccessTokenAsync();

        endpoint.Requests.Count.ShouldBe(expectedRequests);
    }

    [Test]
    public async Task ThrowsWhenGoogleRefusesRefreshToken()
    {
        using var endpoint = GoogleTokenEndpoint.Refusing();
        using var provider = ProviderFor(endpoint, new MovableClock());

        var exception = await Should.ThrowAsync<HttpRequestException>(provider.GetAccessTokenAsync());

        (exception.StatusCode, exception.Message.Contains("invalid_grant", StringComparison.Ordinal))
            .ShouldBe((HttpStatusCode.BadRequest, true));
    }

    private static GoogleTokenProvider ProviderFor(GoogleTokenEndpoint endpoint, MovableClock clock)
    {
        var clients = A.Fake<IHttpClientFactory>();
        A.CallTo(() => clients.CreateClient(A<string>._)).ReturnsLazily(() => new HttpClient(endpoint, disposeHandler: false));
        return new GoogleTokenProvider(GoogleClients.Valid, clients, clock);
    }
}
