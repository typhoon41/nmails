using System.Net;
using GMForce.Emails.Tests.Clients.Outcomes;

namespace GMForce.Emails.Tests.Clients.Sources;

internal static class RefusedTokenSource
{
    public static IEnumerable<TestCaseData> Cases =>
    [
        new TestCaseData(new RefusedTokenData(HttpStatusCode.BadRequest, GoogleAccount.Refused,
            new RefusalOutcome(HttpStatusCode.BadRequest, $"Google refused the refresh token: {GoogleAccount.Refused}")))
            .SetArgDisplayNames("revokedRefreshToken"),
        new TestCaseData(new RefusedTokenData(HttpStatusCode.OK, "null",
            new RefusalOutcome(null, "Google answered the refresh token with an empty body.")))
            .SetArgDisplayNames("emptyBody"),
    ];
}
