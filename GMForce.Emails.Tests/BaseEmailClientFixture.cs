using MimeKit;

namespace GMForce.Emails.Tests;
internal sealed class BaseEmailClientFixture
{
    private TestableEmailClient _testableEmailClient = null!;

    [SetUp]
    public void SetUp()
    {
        var settings = new SmtpSettings
        {
            Server = "smtp.test.com",
            Port = 587,
            Username = Recipients.Valid,
            FromDescription = "GMForce Test"
        };
        _testableEmailClient = new TestableEmailClient(settings, A.Fake<ILogger<BaseEmailClient>>());
    }

    [Test]
    public void CreateMimeFromSetsSubject()
    {
        var email = new EmailMessageBuilder().WithSubject(Subjects.Valid).Build();

        using var message = _testableEmailClient.ExposeCreateMimeFrom(email);

        message.Subject.ShouldBe(Subjects.Valid);
    }

    [Test]
    public void CreateMimeFromSetsHtmlBody()
    {
        var email = new EmailMessageBuilder().WithContent(Contents.Valid).Build();

        using var message = _testableEmailClient.ExposeCreateMimeFrom(email);

        message.HtmlBody.ShouldBe(Contents.Valid);
    }

    [Test]
    public void CreateMimeFromSetsFromAddress()
    {
        var email = new EmailMessageBuilder().Build();

        using var message = _testableEmailClient.ExposeCreateMimeFrom(email);

        var from = message.From.Mailboxes.ShouldHaveSingleItem();
        from.Address.ShouldBe(Recipients.Valid);
        from.Name.ShouldBe("GMForce Test");
    }

    [Test]
    public void CreateMimeFromAddsAllRecipients()
    {
        var email = new EmailMessageBuilder().WithTo(Recipients.Valid, Recipients.Secondary).Build();

        using var message = _testableEmailClient.ExposeCreateMimeFrom(email);

        message.To.Mailboxes.Select(m => m.Address).ShouldBe([Recipients.Valid, Recipients.Secondary]);
    }

    [Test]
    public void CreateMimeFromThrowsWhenEmailIsNull()
    {
        Action act = () => _testableEmailClient.ExposeCreateMimeFrom(null!);

        Should.Throw<ArgumentNullException>(act);
    }

    private sealed class TestableEmailClient(BaseSmtpSettings settings, ILogger<BaseEmailClient> logger)
        : BaseEmailClient(settings, logger)
    {
        public MimeMessage ExposeCreateMimeFrom(EmailMessage email)
        {
            return CreateMimeFrom(email);
        }

        protected override SmtpClient CreateSmtpClient()
        {
            return SmtpClients.Fake();
        }
    }
}
