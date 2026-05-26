namespace GMForce.Emails.Tests.Services;
internal sealed class EmailSenderFixture
{
    private IEmailClient _emailClient = null!;
    private EmailSender _emailSender = null!;

    [SetUp]
    public void SetUp()
    {
        _emailClient = A.Fake<IEmailClient>();
        _emailSender = new EmailSender(_emailClient);
    }

    [Test]
    public async Task SendWithTemplateDelegatesToEmailClient()
    {
        var template = new TestEmailTemplate();

        await _emailSender.Send(Recipients.Valid, template, Subjects.Valid);

        A.CallTo(() => _emailClient.Send(A<EmailMessage>._))
            .MustHaveHappenedOnceExactly();
    }

    [Test]
    public async Task SendWithRawContentDelegatesToEmailClient()
    {
        await _emailSender.Send(Recipients.Valid, Subjects.Valid, Contents.Valid);

        A.CallTo(() => _emailClient.Send(A<EmailMessage>._))
            .MustHaveHappenedOnceExactly();
    }

    [Test]
    public async Task SendPassesCorrectSubjectToEmailClient()
    {
        await _emailSender.Send(Recipients.Valid, Subjects.Valid, Contents.Valid);

        A.CallTo(() => _emailClient.Send(A<EmailMessage>.That.Matches(m => m.Subject == Subjects.Valid)))
            .MustHaveHappenedOnceExactly();
    }

    [Test]
    public async Task SendPassesCorrectRecipientToEmailClient()
    {
        await _emailSender.Send(Recipients.Valid, Subjects.Valid, Contents.Valid);

        A.CallTo(() => _emailClient.Send(A<EmailMessage>.That.Matches(m => m.To.Contains(Recipients.Valid))))
            .MustHaveHappenedOnceExactly();
    }

    [Test]
    public async Task SendWithTemplatePassesCorrectSubject()
    {
        var template = new TestEmailTemplate();

        await _emailSender.Send(Recipients.Valid, template, Subjects.Valid);

        A.CallTo(() => _emailClient.Send(A<EmailMessage>.That.Matches(m => m.Subject == Subjects.Valid)))
            .MustHaveHappenedOnceExactly();
    }

    private sealed class TestEmailTemplate : BaseEmailTemplate
    {
        protected override string TemplatePath
        {
            get { return string.Empty; }
        }

        public override Task<string> GenerateEmailContent()
        {
            return Task.FromResult(Contents.Valid);
        }
    }
}
