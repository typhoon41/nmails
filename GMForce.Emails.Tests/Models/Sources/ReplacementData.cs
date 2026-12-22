namespace GMForce.Emails.Tests.Models.Sources;

internal sealed record ReplacementData(string Template, IDictionary<string, string> Replacements, string Expected);
