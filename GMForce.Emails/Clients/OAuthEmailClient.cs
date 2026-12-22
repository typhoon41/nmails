using GMForce.Emails.Contracts;
using GMForce.Emails.Models;
using MailKit.Security;
using Microsoft.Extensions.Logging;

namespace GMForce.Emails.Clients;

public class OAuthEmailClient(OAuthSettings settings, IOAuthTokenProvider tokenProvider, ILogger<OAuthEmailClient> logger)
    : BaseEmailClient(settings, logger), IEmailClient
{
    private readonly IOAuthTokenProvider _tokenProvider = tokenProvider ?? throw new ArgumentNullException(nameof(tokenProvider));

    public Task Send(EmailMessage email, CancellationToken cancellationToken = default) =>
        SendOverSmtp(
            email,
            async smtpClient =>
            {
                var token = await _tokenProvider.GetAccessToken(cancellationToken);
                await smtpClient.AuthenticateAsync(new SaslMechanismOAuth2(Settings.Username, token), cancellationToken);
            },
            cancellationToken);
}
