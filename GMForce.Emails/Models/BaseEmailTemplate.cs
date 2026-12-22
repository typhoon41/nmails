namespace GMForce.Emails.Models;

public abstract class BaseEmailTemplate
{
    protected abstract string TemplatePath { get; }
    protected virtual IDictionary<string, string> Replacements { get; } = new Dictionary<string, string>();

    public virtual async Task<string> GenerateEmailContent(CancellationToken cancellationToken = default)
    {
        var template = await File.ReadAllTextAsync(TemplatePath, cancellationToken);

        return Replacements.Aggregate(template, (content, replacement) =>
            content.Replace(replacement.Key, replacement.Value, StringComparison.Ordinal));
    }
}
