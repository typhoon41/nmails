namespace GMForce.Emails.Models;

public class EmailMessage
{
    public string Subject { get; }
    public string Content { get; }
    public IReadOnlyCollection<string> To { get; }

    public EmailMessage(string subject, string content, IEnumerable<string> to)
    {
        Subject = subject ?? throw new ArgumentNullException(nameof(subject));
        Content = content ?? throw new ArgumentNullException(nameof(content));
        ArgumentNullException.ThrowIfNull(to);
        To = [.. to];

        if (To.Count == 0)
        {
            throw new InvalidOperationException("You cannot create an email message without receivers!");
        }
    }
}
