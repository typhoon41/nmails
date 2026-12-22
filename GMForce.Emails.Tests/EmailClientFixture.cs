using System.Globalization;
using GMForce.Emails.Tests.Clients.Outcomes;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Testing;

namespace GMForce.Emails.Tests;

internal sealed class EmailClientFixture
{
    [Test]
    public async Task SendAfterPasswordSignIn()
    {
        using var conversation = new SmtpConversation();
        var emailClient = conversation.Join(ClientLoggingTo(new FakeLogger<EmailClient>()));

        await emailClient.Send(new EmailMessageBuilder().Build(), TestContext.CurrentContext.CancellationToken);

        conversation.Outcome.ShouldEqual(SmtpOutcome.ExpectedFor($"password {Mailbox.Address} {Mailbox.Password}"));
    }

    [Test]
    public async Task LogHowLongSendingTook()
    {
        var logger = new FakeLogger<EmailClient>();
        using var conversation = new SmtpConversation(connectionTime: TimeSpan.FromMilliseconds(100));
        var emailClient = conversation.Join(ClientLoggingTo(logger));

        await emailClient.Send(new EmailMessageBuilder().Build(), TestContext.CurrentContext.CancellationToken);

        Assert.That(ElapsedMilliseconds(logger), Is.Positive);
    }

    private static EmailClient ClientLoggingTo(ILogger<EmailClient> logger) => A.Fake<EmailClient>(options => options
        .WithArgumentsForConstructor(() => new EmailClient(Mailbox.WithPassword, logger)).CallsBaseMethods());

    private static long ElapsedMilliseconds(FakeLogger logger) =>
        long.Parse(logger.LatestRecord.GetStructuredStateValue("ElapsedMilliseconds") ?? "0", CultureInfo.InvariantCulture);
}
