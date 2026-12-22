namespace GMForce.Emails.Tests.Arrangement.Builders;

internal sealed class EmailMessageBuilder
{
    private IEnumerable<string> _recipients = [Recipients.Customer];

    internal EmailMessageBuilder WithRecipients(IEnumerable<string> recipients)
    {
        _recipients = recipients;
        return this;
    }

    internal EmailMessage Build() => new(Welcome.Subject, Welcome.Content, _recipients);
}
