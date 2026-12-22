using GMForce.Emails.Tests.Models.Sources;

namespace GMForce.Emails.Tests.Models;

internal sealed class BaseEmailTemplateFixture
{
    [TestCaseSource(typeof(ReplacementSource), nameof(ReplacementSource.Cases))]
    public async Task FillTokensFromReplacements(ReplacementData row)
    {
        using var folder = new TemporaryFolder();
        var template = EmailTemplates.StoredAt(await folder.Store(row.Template), row.Replacements);

        var content = await template.GenerateEmailContent(TestContext.CurrentContext.CancellationToken);

        content.ShouldEqual(row.Expected);
    }
}
