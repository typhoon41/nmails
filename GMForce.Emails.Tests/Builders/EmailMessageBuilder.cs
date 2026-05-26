namespace GMForce.Emails.Tests.Builders;
internal sealed class EmailMessageBuilder
{
    private string _subject = Subjects.Valid;
    private string _content = Contents.Valid;
    private IEnumerable<string> _to = [Recipients.Valid];

    public EmailMessageBuilder WithSubject(string subject)
    {
        _subject = subject;
        return this;
    }

    public EmailMessageBuilder WithContent(string content)
    {
        _content = content;
        return this;
    }

    public EmailMessageBuilder WithTo(params string[] to)
    {
        _to = to;
        return this;
    }

    public EmailMessage Build()
    {
        return new(_subject, _content, _to);
    }
}
