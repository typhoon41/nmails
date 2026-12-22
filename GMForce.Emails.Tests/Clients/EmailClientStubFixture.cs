using GMForce.Emails.Clients;
using GMForce.Emails.Tests.Clients.Outcomes;
using Microsoft.Extensions.Logging.Testing;

namespace GMForce.Emails.Tests.Clients;

internal sealed class EmailClientStubFixture
{
    [Test]
    public async Task WriteEmailToMissingFolder()
    {
        using var pickup = new TemporaryFolder();
        var email = new EmailMessageBuilder().WithRecipients([Recipients.Customer, Recipients.Colleague]).Build();

        await StubWritingTo(pickup).Send(email, TestContext.CurrentContext.CancellationToken);

        var written = await ReceivedEmail.StoredAt(pickup.Files.Single());
        written.ShouldEqual(ReceivedEmail.ExpectedFor(Recipients.Customer, Recipients.Colleague));
    }

    [Test]
    public async Task KeepEverySimultaneousEmail()
    {
        const int emails = 1000;
        using var pickup = new TemporaryFolder();
        var stub = StubWritingTo(pickup);

        await Parallel.ForAsync(0, emails, TestContext.CurrentContext.CancellationToken,
            async (_, cancellationToken) => await stub.Send(new EmailMessageBuilder().Build(), cancellationToken));

        pickup.Files.Length.ShouldEqual(emails);
    }

    private static EmailClientStub StubWritingTo(TemporaryFolder pickup) =>
        new(Mailbox.WithPassword with { PickupDirectoryLocation = pickup.Location }, new FakeLogger<EmailClientStub>());
}
