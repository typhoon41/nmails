using System.Net;
using System.Text;
using GMForce.Emails.Tests.Clients.Outcomes;
using MailKit;
using MailKit.Net.Smtp;
using MailKit.Security;

namespace GMForce.Emails.Tests.Arrangement.Builders;

/// <summary>A faked SMTP client that notes each step it is asked for, reading the email before the sender disposes it.</summary>
internal sealed class SmtpConversation : IDisposable
{
    private readonly List<string> _steps = [];
    private readonly SmtpClient _smtpClient = A.Fake<SmtpClient>();
    private ReceivedEmail? _email;

    internal SmtpConversation(TimeSpan connectionTime = default)
    {
        _ = A.CallTo(() => _smtpClient.ConnectAsync(A<string>._, A<int>._, A<SecureSocketOptions>._, A<CancellationToken>._))
            .Invokes((string server, int port, SecureSocketOptions security, CancellationToken _) =>
                _steps.Add($"connect {server}:{port} {security}"))
            .ReturnsLazily(() => Task.Delay(connectionTime));
        _ = A.CallTo(() => _smtpClient.AuthenticateAsync(A<Encoding>._, A<ICredentials>._, A<CancellationToken>._))
            .Invokes((Encoding _, ICredentials credentials, CancellationToken _) => SignIn("password", credentials));
        _ = A.CallTo(() => _smtpClient.AuthenticateAsync(A<SaslMechanism>._, A<CancellationToken>._))
            .Invokes((SaslMechanism mechanism, CancellationToken _) => SignIn(mechanism.MechanismName, mechanism.Credentials));
        _ = A.CallTo(_smtpClient).Where(call => call.Method.Name == nameof(SmtpClient.SendAsync)).WithReturnType<Task<SendResult>>()
            .Invokes(call => Receive(call.Arguments.OfType<ISendRequest>().Single()));
        _ = A.CallTo(() => _smtpClient.DisconnectAsync(A<bool>._, A<CancellationToken>._))
            .Invokes((bool quit, CancellationToken _) => _steps.Add($"disconnect {quit}"));
    }

    internal SmtpOutcome Outcome => new(_steps, _email);

    /// <remarks>The factory method is protected, so it can only be named by text.</remarks>
    internal TClient Join<TClient>(TClient emailClient) where TClient : BaseEmailClient
    {
        _ = A.CallTo(emailClient).Where(call => call.Method.Name == "CreateSmtpClient").WithReturnType<SmtpClient>().Returns(_smtpClient);
        return emailClient;
    }

    public void Dispose() => _smtpClient.Dispose();

    private void SignIn(string method, ICredentials credentials)
    {
        var credential = credentials.GetCredential(new Uri($"smtp://{Mailbox.Server}"), method);
        _steps.Add($"sign in {method} {credential?.UserName} {credential?.Password}");
    }

    private void Receive(ISendRequest request)
    {
        _steps.Add("send");
        _email = ReceivedEmail.Of(request.Message);
    }
}
