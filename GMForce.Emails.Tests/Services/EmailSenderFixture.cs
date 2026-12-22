using GMForce.Emails.Contracts;
using GMForce.Emails.Services;

namespace GMForce.Emails.Tests.Services;

internal sealed class EmailSenderFixture
{
    [Test]
    public async Task SendRenderedTemplate()
    {
        var emailClient = A.Fake<IEmailClient>();
        var template = A.Fake<BaseEmailTemplate>();
        _ = A.CallTo(() => template.GenerateEmailContent(A<CancellationToken>._)).Returns(Welcome.Content);

        await new EmailSender(emailClient).Send(Recipients.Customer, template, Welcome.Subject, TestContext.CurrentContext.CancellationToken);

        SentThrough(emailClient).ShouldEqual(new EmailMessageBuilder().Build());
    }

    [Test]
    public async Task SendGivenContent()
    {
        var emailClient = A.Fake<IEmailClient>();

        await new EmailSender(emailClient).Send(Recipients.Customer, Welcome.Subject, Welcome.Content);

        SentThrough(emailClient).ShouldEqual(new EmailMessageBuilder().Build());
    }

    private static EmailMessage? SentThrough(IEmailClient emailClient) =>
        Fake.GetCalls(emailClient).Single().GetArgument<EmailMessage>(0);
}
