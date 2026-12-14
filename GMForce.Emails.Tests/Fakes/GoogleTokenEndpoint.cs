using System.Net;

namespace GMForce.Emails.Tests.Fakes;

/// <summary>Stands in for Google's token endpoint: records every request body and answers each with the same response.</summary>
internal sealed class GoogleTokenEndpoint(HttpStatusCode status, string body) : HttpMessageHandler
{
    private readonly List<string> _requests = [];

    public IReadOnlyList<string> Requests
    {
        get { return _requests; }
    }

    public static GoogleTokenEndpoint Granting(string accessToken)
    {
        return new GoogleTokenEndpoint(HttpStatusCode.OK, $$"""{"access_token":"{{accessToken}}","expires_in":3600,"token_type":"Bearer"}""");
    }

    public static GoogleTokenEndpoint Refusing()
    {
        return new GoogleTokenEndpoint(HttpStatusCode.BadRequest, """{"error":"invalid_grant","error_description":"Token has been expired or revoked."}""");
    }

    protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        var form = request.Content is null ? string.Empty : await request.Content.ReadAsStringAsync(cancellationToken);
        _requests.Add($"{request.Method} {request.RequestUri} {form}");
        return new HttpResponseMessage(status) { Content = new StringContent(body) };
    }
}
