namespace GMForce.Emails.Tests.Arrangement.Codebooks;

internal static class GoogleAccount
{
    internal const string RefreshRequest =
        "POST https://oauth2.googleapis.com/token grant_type=refresh_token&client_id=client-id&client_secret=client-secret&refresh_token=refresh-token";

    internal const string Granted = $$"""{"access_token":"{{Mailbox.AccessToken}}","expires_in":3600,"token_type":"Bearer"}""";
    internal const string Refused = """{"error":"invalid_grant","error_description":"Token has been expired or revoked."}""";

    internal static GoogleOAuthSettings Settings => new("client-id", "client-secret", "refresh-token");
}
