namespace GMForce.Emails.Tests.Models.Sources;

/// <remarks>A culture-sensitive search doesn't find a token that a combining mark follows.</remarks>
internal static class ReplacementSource
{
    public static IEnumerable<TestCaseData> Cases =>
    [
        new TestCaseData(new ReplacementData("<p>{{Name}}, {{Day}}, {{Name}}</p>",
            new Dictionary<string, string> { ["{{Name}}"] = "Ana", ["{{Day}}"] = "Monday" }, "<p>Ana, Monday, Ana</p>"))
            .SetArgDisplayNames("severalTokens"),
        new TestCaseData(new ReplacementData("<p>{{Name}}</p>", new Dictionary<string, string>(), "<p>{{Name}}</p>"))
            .SetArgDisplayNames("noReplacements"),
        new TestCaseData(new ReplacementData("<p>{{Name}}\u0301</p>",
            new Dictionary<string, string> { ["{{Name}}"] = "Ana" }, "<p>Ana\u0301</p>"))
            .SetArgDisplayNames("combiningMarkAfterToken"),
    ];
}
