using MimeKit;

namespace GMForce.Emails.Tests.Clients.Outcomes;

/// <summary>What a recipient sees of an email.</summary>
/// <remarks>Writing an email to a file ends its body with a line break, which is not part of the content.</remarks>
internal sealed record ReceivedEmail(string SenderName, string Sender, IReadOnlyList<string> Recipients, string Subject, string Html)
{
    internal static ReceivedEmail ExpectedFor(params string[] recipients) =>
        new(Mailbox.Name, Mailbox.Address, recipients, Welcome.Subject, Welcome.Content);

    internal static ReceivedEmail Of(MimeMessage message)
    {
        var sender = message.From.Mailboxes.Single();
        return new(sender.Name ?? string.Empty, sender.Address, [.. message.To.Mailboxes.Select(mailbox => mailbox.Address)],
            message.Subject ?? string.Empty, message.HtmlBody?.TrimEnd() ?? string.Empty);
    }

    internal static async Task<ReceivedEmail> StoredAt(string filePath)
    {
        using var message = await MimeMessage.LoadAsync(filePath, TestContext.CurrentContext.CancellationToken);
        return Of(message);
    }
}
