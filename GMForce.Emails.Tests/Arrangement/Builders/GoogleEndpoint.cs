using System.Net;

namespace GMForce.Emails.Tests.Arrangement.Builders;

/// <summary>Google's token endpoint, faked: gives every request the same answer and notes it while its form is still readable.</summary>
internal sealed class GoogleEndpoint : IDisposable
{
    private readonly HttpMessageHandler _handler = A.Fake<HttpMessageHandler>();
    private readonly List<string> _requests = [];

    internal GoogleEndpoint(string answer, HttpStatusCode status = HttpStatusCode.OK)
    {
        _ = A.CallTo(_handler).Where(call => call.Method.Name == "SendAsync").WithReturnType<Task<HttpResponseMessage>>()
            .ReturnsLazily(async (HttpRequestMessage request, CancellationToken cancellationToken) =>
            {
                var form = request.Content is null ? string.Empty : await request.Content.ReadAsStringAsync(cancellationToken);
                _requests.Add($"{request.Method} {request.RequestUri} {form}");
                return new HttpResponseMessage(status) { Content = new StringContent(answer) };
            });

        _ = A.CallTo(() => Clients.CreateClient(A<string>._)).ReturnsLazily(() => new HttpClient(_handler, disposeHandler: false));
    }

    internal IHttpClientFactory Clients { get; } = A.Fake<IHttpClientFactory>();

    internal IReadOnlyList<string> Requests => _requests;

    public void Dispose() => _handler.Dispose();
}
