namespace GMForce.Emails.Tests;
internal static class OAuthConfigs
{
    public static OAuthSettings Valid => new()
    {
        Server = "smtp.test.com",
        Port = 587,
        Username = Recipients.Valid,
        FromDescription = "GMForce Test"
    };
}
