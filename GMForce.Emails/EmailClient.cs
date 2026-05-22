using System.Diagnostics;
using GMForce.Emails.Contracts;
using GMForce.Emails.Models;
using MailKit.Security;
using Microsoft.Extensions.Logging;
using SmtpClient = MailKit.Net.Smtp.SmtpClient;

namespace GMForce.Emails;

public class EmailClient(SmtpSettings settings, ILogger<EmailClient> logger) : BaseEmailClient(settings, logger), IEmailClient
{
    public async Task Send(EmailMessage email)
    {
        var stopWatch = new Stopwatch();

        using var message = CreateMimeFrom(email);
        using (var smtpClient = new SmtpClient())
        {
            await smtpClient.ConnectAsync(Settings.Server, Settings.Port, SecureSocketOptions.StartTls);
            await smtpClient.AuthenticateAsync(Settings.Username, Settings.Password);
            _ = await smtpClient.SendAsync(message);
            await smtpClient.DisconnectAsync(true);
        }

        logger.LogDebug("Email {Subject}, using host: {Server} and port: {Port}, sent in [{ElapsedMilliseconds}ms]",
            message.Subject, Settings.Server, Settings.Port, stopWatch.ElapsedMilliseconds);
    }
}
