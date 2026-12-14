namespace GMForce.Emails.Tests.Clients.Sources;

internal static class TokenLifetimeSource
{
    public static IEnumerable<TestCaseData> Cases()
    {
        yield return new TestCaseData(TimeSpan.Zero, 1).SetName("ReusesTokenRightAway");
        yield return new TestCaseData(new TimeSpan(0, 58, 59), 1).SetName("ReusesTokenUntilMinuteBeforeExpiry");
        yield return new TestCaseData(TimeSpan.FromMinutes(59), 2).SetName("RefreshesTokenMinuteBeforeExpiry");
        yield return new TestCaseData(TimeSpan.FromHours(2), 2).SetName("RefreshesExpiredToken");
    }
}
