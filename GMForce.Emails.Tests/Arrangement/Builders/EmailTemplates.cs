namespace GMForce.Emails.Tests.Arrangement.Builders;

/// <summary>Faked templates that render through the real base class.</summary>
internal static class EmailTemplates
{
    /// <remarks>Both properties are protected, so they can only be named by text.</remarks>
    internal static BaseEmailTemplate StoredAt(string filePath, IDictionary<string, string> replacements)
    {
        var template = A.Fake<BaseEmailTemplate>(options => options.CallsBaseMethods());
        _ = A.CallTo(template).Where(call => call.Method.Name == "get_TemplatePath").WithReturnType<string>().Returns(filePath);
        _ = A.CallTo(template).Where(call => call.Method.Name == "get_Replacements").WithReturnType<IDictionary<string, string>>()
            .Returns(replacements);
        return template;
    }
}
