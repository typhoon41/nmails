using System.Diagnostics;
using GMForce.Emails.Models;
using MailKit;
using MailKit.Security;
using Microsoft.Extensions.Logging;
using MimeKit;
using MimeKit.Text;
using SmtpClient = MailKit.Net.Smtp.SmtpClient;

namespace GMForce.Emails;

public abstract class BaseEmailClient(BaseSmtpSettings settings, ILogger<BaseEmailClient> logger)
{
    protected ILogger<BaseEmailClient> Logger { get; } = logger ?? throw new ArgumentNullException(nameof(logger));
    protected BaseSmtpSettings Settings { get; } = settings ?? throw new ArgumentNullException(nameof(settings));

    protected virtual SmtpClient CreateSmtpClient() => new();

    protected MimeMessage CreateMimeFrom(EmailMessage email)
    {
        ArgumentNullException.ThrowIfNull(email);

        var message = new MimeMessage();
        message.To.AddRange(email.To.Select(address => new MailboxAddress(address, address)));
        message.From.Add(new MailboxAddress(Settings.FromDescription, Settings.Username));
        message.Subject = email.Subject;
        message.Body = new TextPart(TextFormat.Html)
        {
            Text = email.Content
        };

        return message;
    }

    /// <summary>Sends the email over StartTLS, signing in through <paramref name="authenticate"/> once connected.</summary>
    protected async Task SendOverSmtp(EmailMessage email, Func<SmtpClient, Task> authenticate, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(authenticate);

        var startedAt = Stopwatch.GetTimestamp();

        using var message = CreateMimeFrom(email);
        using (var smtpClient = CreateSmtpClient())
        {
            await smtpClient.ConnectAsync(Settings.Server, Settings.Port, SecureSocketOptions.StartTls, cancellationToken);
            await authenticate(smtpClient);
            _ = await smtpClient.SendAsync(message, cancellationToken);
            await smtpClient.DisconnectAsync(true, cancellationToken);
        }

        Logger.LogDebug("Email {Subject}, using host: {Server} and port: {Port}, sent in [{ElapsedMilliseconds}ms]",
            message.Subject, Settings.Server, Settings.Port, (long)Stopwatch.GetElapsedTime(startedAt).TotalMilliseconds);
    }
}
