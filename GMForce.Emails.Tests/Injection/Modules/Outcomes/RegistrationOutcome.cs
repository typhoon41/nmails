using Autofac;
using GMForce.Bricks.Logging.Contracts;
using GMForce.Emails.Contracts;

namespace GMForce.Emails.Tests.Injection.Modules.Outcomes;

/// <summary>What an application gets from the container after registering a module.</summary>
internal sealed record RegistrationOutcome(string EmailClient, bool SendsTemplates, bool SendsContent)
{
    internal static RegistrationOutcome Of(IContainer container) => new(container.Resolve<IEmailClient>().GetType().Name,
        container.IsRegistered<ISendEmailTemplate>(), container.IsRegistered<ISendEmail>());
}
