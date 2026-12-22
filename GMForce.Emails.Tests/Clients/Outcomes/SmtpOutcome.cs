namespace GMForce.Emails.Tests.Clients.Outcomes;

/// <summary>The steps the SMTP server was asked for, in order, and the email it was handed.</summary>
internal sealed record SmtpOutcome(IReadOnlyList<string> Steps, ReceivedEmail? Email)
{
    internal static SmtpOutcome ExpectedFor(string signIn) => new(
        [$"connect {Mailbox.Server}:{Mailbox.Port} StartTls", $"sign in {signIn}", "send", "disconnect True"],
        ReceivedEmail.ExpectedFor(Recipients.Customer));
}
