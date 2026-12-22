using GMForce.Emails.Contracts;
using GMForce.Emails.Models;
using Microsoft.Extensions.Logging;

namespace GMForce.Emails;

public class EmailClient(SmtpSettings settings, ILogger<EmailClient> logger) : BaseEmailClient(settings, logger), IEmailClient
{
    private readonly SmtpSettings _settings = settings;

    public Task Send(EmailMessage email, CancellationToken cancellationToken = default) =>
        SendOverSmtp(
            email,
            smtpClient => smtpClient.AuthenticateAsync(_settings.Username, _settings.Password, cancellationToken),
            cancellationToken);
}
