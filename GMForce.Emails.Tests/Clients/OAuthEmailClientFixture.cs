namespace GMForce.Emails.Tests.Clients;
internal sealed class OAuthEmailClientFixture
{
    private IOAuthTokenProvider _tokenProvider = null!;
    private SmtpClient _smtpClient = null!;
    private TestableOAuthEmailClient _testableOAuthEmailClient = null!;

    [TearDown]
    public void TearDown()
    {
        _smtpClient.Dispose();
    }

    [SetUp]
    public void SetUp()
    {
        _tokenProvider = A.Fake<IOAuthTokenProvider>();
        _smtpClient = SmtpClients.Fake();

        A.CallTo(() => _tokenProvider.GetAccessTokenAsync()).Returns(Tokens.Valid);

        _testableOAuthEmailClient = new TestableOAuthEmailClient(OAuthConfigs.Valid, _tokenProvider, A.Fake<ILogger<OAuthEmailClient>>(), _smtpClient);
    }

    [Test]
    public async Task SendCallsGetAccessTokenAsyncOnce()
    {
        var email = new EmailMessageBuilder().Build();

        await _testableOAuthEmailClient.Send(email);

        A.CallTo(() => _tokenProvider.GetAccessTokenAsync())
            .MustHaveHappenedOnceExactly();
    }

    [Test]
    public async Task SendAuthenticatesWithOAuthMechanism()
    {
        var email = new EmailMessageBuilder().Build();

        await _testableOAuthEmailClient.Send(email);

        A.CallTo(() => _smtpClient.AuthenticateAsync(
                A<SaslMechanism>.That.Matches(m => m is SaslMechanismOAuth2),
                A<CancellationToken>._))
            .MustHaveHappenedOnceExactly();
    }

    private sealed class TestableOAuthEmailClient(
        OAuthSettings settings,
        IOAuthTokenProvider tokenProvider,
        ILogger<OAuthEmailClient> logger,
        SmtpClient smtpClient) : OAuthEmailClient(settings, tokenProvider, logger)
    {
        private readonly SmtpClient _smtpClient = smtpClient;

        protected override SmtpClient CreateSmtpClient()
        {
            return _smtpClient;
        }
    }
}
