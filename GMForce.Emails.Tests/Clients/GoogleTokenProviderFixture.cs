using GMForce.Emails.Clients;
using GMForce.Emails.Tests.Clients.Outcomes;
using GMForce.Emails.Tests.Clients.Sources;
using Microsoft.Extensions.Time.Testing;

namespace GMForce.Emails.Tests.Clients;

internal sealed class GoogleTokenProviderFixture
{
    [Test]
    public async Task ExchangeRefreshTokenForAccessToken()
    {
        using var endpoint = new GoogleEndpoint(GoogleAccount.Granted);
        using var provider = ProviderFor(endpoint, new FakeTimeProvider());

        var accessToken = await provider.GetAccessToken(TestContext.CurrentContext.CancellationToken);

        new TokenOutcome(accessToken, endpoint.Requests).ShouldEqual(TokenOutcome.Expected);
    }

    [TestCaseSource(typeof(TokenLifetimeSource), nameof(TokenLifetimeSource.Cases))]
    public async Task AskAgainOnlyWhenTokenRunsOut(TokenLifetimeData row)
    {
        using var endpoint = new GoogleEndpoint(GoogleAccount.Granted);
        var clock = new FakeTimeProvider();
        using var provider = ProviderFor(endpoint, clock);
        _ = await provider.GetAccessToken(TestContext.CurrentContext.CancellationToken);
        clock.Advance(row.Elapsed);

        _ = await provider.GetAccessToken(TestContext.CurrentContext.CancellationToken);

        endpoint.Requests.Count.ShouldEqual(row.ExpectedRequests);
    }

    [TestCaseSource(typeof(RefusedTokenSource), nameof(RefusedTokenSource.Cases))]
    public async Task ReportWhyGoogleGaveNoToken(RefusedTokenData row)
    {
        using var endpoint = new GoogleEndpoint(row.Answer, row.Status);
        using var provider = ProviderFor(endpoint, new FakeTimeProvider());

        var failure = await Failure.Of<HttpRequestException>(() => provider.GetAccessToken(TestContext.CurrentContext.CancellationToken));

        RefusalOutcome.Of(failure).ShouldEqual(row.Expected);
    }

    [Test]
    public void StopWhenCancelled()
    {
        using var endpoint = new GoogleEndpoint(GoogleAccount.Granted);
        using var provider = ProviderFor(endpoint, new FakeTimeProvider());

        Func<Task> act = () => provider.GetAccessToken(new CancellationToken(canceled: true));

        act.ShouldBeCancelled();
    }

    private static GoogleTokenProvider ProviderFor(GoogleEndpoint endpoint, TimeProvider clock) =>
        new(GoogleAccount.Settings, endpoint.Clients, clock);
}
