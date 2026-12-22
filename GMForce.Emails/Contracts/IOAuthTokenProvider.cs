namespace GMForce.Emails.Contracts;

public interface IOAuthTokenProvider
{
    Task<string> GetAccessToken(CancellationToken cancellationToken = default);
}
