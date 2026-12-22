using System.Diagnostics;
using GMForce.Emails.Contracts;
using GMForce.Emails.Models;
using MailKit;
using MailKit.Security;
using Microsoft.Extensions.Logging;

namespace GMForce.Emails.Clients;

public class OAuthEmailClient(OAuthSettings settings, IOAuthTokenProvider tokenProvider, ILogger<OAuthEmailClient> logger)
    : BaseEmailClient(settings, logger), IEmailClient
{
    private readonly IOAuthTokenProvider _tokenProvider = tokenProvider ?? throw new ArgumentNullException(nameof(tokenProvider));

    public async Task Send(EmailMessage email)
    {
        var stopWatch = Stopwatch.StartNew();

        using var message = CreateMimeFrom(email);
        using (var smtpClient = CreateSmtpClient())
        {
            await smtpClient.ConnectAsync(Settings.Server, Settings.Port, SecureSocketOptions.StartTls);
            var token = await _tokenProvider.GetAccessTokenAsync();
            var oauth2 = new SaslMechanismOAuth2(Settings.Username, token);
            await smtpClient.AuthenticateAsync(oauth2);
            _ = await smtpClient.SendAsync(message);
            await smtpClient.DisconnectAsync(true);
        }

        logger.LogDebug("Email {Subject}, using host: {Server} and port: {Port}, sent in [{ElapsedMilliseconds}ms]",
            message.Subject, Settings.Server, Settings.Port, stopWatch.ElapsedMilliseconds);
    }
}
