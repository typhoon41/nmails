namespace GMForce.Emails.Tests;

internal static class GoogleClients
{
    public const string RefreshGrant =
        "POST https://oauth2.googleapis.com/token grant_type=refresh_token&client_id=client-id&client_secret=client-secret&refresh_token=refresh-token";

    public static GoogleOAuthSettings Valid
    {
        get { return new GoogleOAuthSettings("client-id", "client-secret", "refresh-token"); }
    }
}
