namespace GMForce.Emails.Tests.Arrangement.Builders;

/// <summary>A folder only one test uses, not yet created, and deleted with everything in it afterwards.</summary>
internal sealed class TemporaryFolder : IDisposable
{
    internal string Location { get; } = Path.Combine(Path.GetTempPath(), $"gmforce-emails-{Guid.NewGuid()}");

    internal string[] Files => Directory.GetFiles(Location);

    internal async Task<string> Store(string content)
    {
        _ = Directory.CreateDirectory(Location);
        var filePath = Path.Combine(Location, "Template.html");
        await File.WriteAllTextAsync(filePath, content, TestContext.CurrentContext.CancellationToken);
        return filePath;
    }

    public void Dispose()
    {
        if (Directory.Exists(Location))
        {
            Directory.Delete(Location, recursive: true);
        }
    }
}
