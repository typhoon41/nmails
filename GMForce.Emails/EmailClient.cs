using System.Diagnostics;
using GMForce.Emails.Contracts;
using GMForce.Emails.Models;
using MailKit;
using MailKit.Security;
using Microsoft.Extensions.Logging;

namespace GMForce.Emails;

public class EmailClient(SmtpSettings settings, ILogger<EmailClient> logger) : BaseEmailClient(settings, logger), IEmailClient
{
    public async Task Send(EmailMessage email, CancellationToken cancellationToken = default)
    {
        var stopWatch = Stopwatch.StartNew();

        using var message = CreateMimeFrom(email);
        using (var smtpClient = CreateSmtpClient())
        {
            await smtpClient.ConnectAsync(Settings.Server, Settings.Port, SecureSocketOptions.StartTls, cancellationToken);
            await smtpClient.AuthenticateAsync(Settings.Username, settings.Password, cancellationToken);
            _ = await smtpClient.SendAsync(message, cancellationToken);
            await smtpClient.DisconnectAsync(true, cancellationToken);
        }

        logger.LogDebug("Email {Subject}, using host: {Server} and port: {Port}, sent in [{ElapsedMilliseconds}ms]",
            message.Subject, Settings.Server, Settings.Port, stopWatch.ElapsedMilliseconds);
    }
}
