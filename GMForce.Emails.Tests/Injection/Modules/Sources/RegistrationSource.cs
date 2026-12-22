using GMForce.Emails.Clients;
using GMForce.Emails.Injection.Modules;
using GMForce.Emails.Tests.Injection.Modules.Outcomes;

namespace GMForce.Emails.Tests.Injection.Modules.Sources;

internal static class RegistrationSource
{
    public static IEnumerable<TestCaseData> Cases =>
    [
        new TestCaseData(new RegistrationData(new EmailModule(withTemplateSender: true), Mailbox.WithPassword,
            new RegistrationOutcome(nameof(EmailClient), true, true))).SetArgDisplayNames("password"),
        new TestCaseData(new RegistrationData(new EmailModule(withTemplateSender: false),
            Mailbox.WithPassword with { UsePickupDirectory = true },
            new RegistrationOutcome(nameof(EmailClientStub), false, false))).SetArgDisplayNames("passwordPickupWithoutSender"),
        new TestCaseData(new RegistrationData(new OAuthEmailModule(withTemplateSender: true), Mailbox.WithOAuth,
            new RegistrationOutcome(nameof(OAuthEmailClient), true, true))).SetArgDisplayNames("oauth"),
        new TestCaseData(new RegistrationData(new OAuthEmailModule(withTemplateSender: false),
            Mailbox.WithOAuth with { UsePickupDirectory = true },
            new RegistrationOutcome(nameof(EmailClientStub), false, false))).SetArgDisplayNames("oauthPickupWithoutSender"),
    ];
}
