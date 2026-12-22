namespace GMForce.Emails.Tests.Clients.Outcomes;

/// <summary>The access token a caller got and what Google was asked for it.</summary>
internal sealed record TokenOutcome(string AccessToken, IReadOnlyList<string> Requests)
{
    internal static TokenOutcome Expected => new(Mailbox.AccessToken, [GoogleAccount.RefreshRequest]);
}
