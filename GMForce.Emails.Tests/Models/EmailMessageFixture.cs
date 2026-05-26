namespace GMForce.Emails.Tests.Models;
internal sealed class EmailMessageFixture
{
    [Test]
    public void ThrowsWhenSubjectIsNull()
    {
        Action act = () => _ = new EmailMessage(null!, Contents.Valid, [Recipients.Valid]);

        Should.Throw<ArgumentNullException>(act);
    }

    [Test]
    public void ThrowsWhenContentIsNull()
    {
        Action act = () => _ = new EmailMessage(Subjects.Valid, null!, [Recipients.Valid]);

        Should.Throw<ArgumentNullException>(act);
    }

    [Test]
    public void ThrowsWhenRecipientsIsNull()
    {
        Action act = () => _ = new EmailMessage(Subjects.Valid, Contents.Valid, null!);

        Should.Throw<ArgumentNullException>(act);
    }

    [Test]
    public void ThrowsWhenRecipientsIsEmpty()
    {
        Action act = () => _ = new EmailMessage(Subjects.Valid, Contents.Valid, []);

        Should.Throw<InvalidOperationException>(act).Message.ShouldContain("receivers");
    }

    [Test]
    public void CreatesMessageWithValidArguments()
    {
        var message = new EmailMessageBuilder().Build();

        message.Subject.ShouldBe(Subjects.Valid);
        message.Content.ShouldBe(Contents.Valid);
        message.To.ShouldContain(Recipients.Valid);
    }

    [Test]
    public void PreservesMultipleRecipients()
    {
        var message = new EmailMessageBuilder().WithTo(Recipients.Valid, Recipients.Secondary).Build();

        message.To.Count().ShouldBe(2);
    }
}
