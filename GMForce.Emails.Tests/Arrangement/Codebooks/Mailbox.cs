namespace GMForce.Emails.Tests.Arrangement.Codebooks;

/// <summary>The account the emails are sent from.</summary>
internal static class Mailbox
{
    internal const string Server = "smtp.example.com";
    internal const int Port = 587;
    internal const string Address = "salon@example.com";
    internal const string Name = "GMForce Test";
    internal const string Password = "mailbox-password";
    internal const string AccessToken = "mailbox-access-token";

    internal static SmtpSettings WithPassword => new()
    {
        Server = Server,
        Port = Port,
        Username = Address,
        Password = Password,
        FromDescription = Name
    };

    internal static OAuthSettings WithOAuth => new()
    {
        Server = Server,
        Port = Port,
        Username = Address,
        FromDescription = Name
    };
}
