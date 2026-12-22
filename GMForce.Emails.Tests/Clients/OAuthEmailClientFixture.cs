using GMForce.Emails.Clients;
using GMForce.Emails.Contracts;
using GMForce.Emails.Tests.Clients.Outcomes;
using Microsoft.Extensions.Logging.Testing;

namespace GMForce.Emails.Tests.Clients;

internal sealed class OAuthEmailClientFixture
{
    [Test]
    public async Task SendAfterAccessTokenSignIn()
    {
        var tokenProvider = A.Fake<IOAuthTokenProvider>();
        _ = A.CallTo(() => tokenProvider.GetAccessToken(A<CancellationToken>._)).Returns(Mailbox.AccessToken);
        using var conversation = new SmtpConversation();
        var emailClient = conversation.Join(ClientSigningInWith(tokenProvider));

        await emailClient.Send(new EmailMessageBuilder().Build(), TestContext.CurrentContext.CancellationToken);

        conversation.Outcome.ShouldEqual(SmtpOutcome.ExpectedFor($"XOAUTH2 {Mailbox.Address} {Mailbox.AccessToken}"));
    }

    private static OAuthEmailClient ClientSigningInWith(IOAuthTokenProvider tokenProvider) => A.Fake<OAuthEmailClient>(options => options
        .WithArgumentsForConstructor(() => new OAuthEmailClient(Mailbox.WithOAuth, tokenProvider, new FakeLogger<OAuthEmailClient>()))
        .CallsBaseMethods());
}
