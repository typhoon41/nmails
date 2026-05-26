namespace GMForce.Emails.Tests.Clients;
internal sealed class EmailClientStubFixture
{
    private EmailClientStub _emailClientStub = null!;

    [SetUp]
    public void SetUp()
    {
        if (Directory.Exists(PickupPaths.Temp))
        {
            Directory.Delete(PickupPaths.Temp, recursive: true);
        }

        var settings = new SmtpSettings
        {
            PickupDirectoryLocation = PickupPaths.Temp,
            Username = Recipients.Valid,
            FromDescription = "GMForce Test"
        };
        _emailClientStub = new EmailClientStub(settings, A.Fake<ILogger<EmailClientStub>>());
    }

    [TearDown]
    public void TearDown()
    {
        if (Directory.Exists(PickupPaths.Temp))
        {
            Directory.Delete(PickupPaths.Temp, recursive: true);
        }
    }

    [Test]
    public async Task SendCreatesPickupDirectoryWhenMissing()
    {
        var email = new EmailMessageBuilder().Build();

        await _emailClientStub.Send(email);

        Directory.Exists(PickupPaths.Temp).ShouldBeTrue();
    }

    [Test]
    public async Task SendWritesEmlFileToPickupDirectory()
    {
        var email = new EmailMessageBuilder().Build();

        await _emailClientStub.Send(email);

        Directory.GetFiles(PickupPaths.Temp).ShouldHaveSingleItem();
    }

    [Test]
    public async Task SendWritesEmlFileWithCorrectSubject()
    {
        var email = new EmailMessageBuilder().WithSubject(Subjects.Valid).Build();

        await _emailClientStub.Send(email);

        var file = Directory.GetFiles(PickupPaths.Temp).ShouldHaveSingleItem();
        var content = await File.ReadAllTextAsync(file);
        content.ShouldContain(Subjects.Valid);
    }
}
