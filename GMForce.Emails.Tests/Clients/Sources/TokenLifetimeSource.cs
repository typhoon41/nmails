namespace GMForce.Emails.Tests.Clients.Sources;

internal static class TokenLifetimeSource
{
    public static IEnumerable<TestCaseData> Cases =>
    [
        new TestCaseData(new TokenLifetimeData(TimeSpan.Zero, 1)).SetArgDisplayNames("rightAway"),
        new TestCaseData(new TokenLifetimeData(new TimeSpan(0, 58, 59), 1)).SetArgDisplayNames("beforeExpiryMargin"),
        new TestCaseData(new TokenLifetimeData(TimeSpan.FromMinutes(59), 2)).SetArgDisplayNames("minuteBeforeExpiry"),
        new TestCaseData(new TokenLifetimeData(TimeSpan.FromHours(2), 2)).SetArgDisplayNames("expired"),
    ];
}
