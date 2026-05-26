namespace GMForce.Emails.Contracts;
public interface IOAuthTokenProvider
{
    Task<string> GetAccessTokenAsync();
}
