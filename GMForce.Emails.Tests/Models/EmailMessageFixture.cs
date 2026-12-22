namespace GMForce.Emails.Tests.Models;

internal sealed class EmailMessageFixture
{
    [Test]
    public void RejectMissingRecipients()
    {
        Action act = () => new EmailMessageBuilder().WithRecipients([]).Build();

        act.ShouldThrow<InvalidOperationException>();
    }

    [Test]
    public void KeepRecipientsGivenAtCreation()
    {
        List<string> recipients = [Recipients.Customer];
        var email = new EmailMessageBuilder().WithRecipients(recipients).Build();

        recipients.Add(Recipients.Colleague);

        email.ShouldEqual(new EmailMessageBuilder().WithRecipients([Recipients.Customer]).Build());
    }
}
