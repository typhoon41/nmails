using GMForce.Bricks.Logging.Contracts;
using GMForce.Emails.Contracts;
using GMForce.Emails.Models;

namespace GMForce.Emails.Services;

public class EmailSender(IEmailClient emailClient) : ISendEmailTemplate, ISendEmail
{
    private readonly IEmailClient _emailClient = emailClient;

    public async Task Send(string emailAddress, BaseEmailTemplate emailTemplate, string title, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(emailTemplate);

        var content = await emailTemplate.GenerateEmailContent(cancellationToken);
        await _emailClient.Send(new EmailMessage(title, content, [emailAddress]), cancellationToken);
    }

    public Task Send(string emailAddress, string title, string content) =>
        _emailClient.Send(new EmailMessage(title, content, [emailAddress]));
}
