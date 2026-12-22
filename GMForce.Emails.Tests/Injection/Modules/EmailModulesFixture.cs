using Autofac;
using GMForce.Emails.Contracts;
using GMForce.Emails.Tests.Injection.Modules.Outcomes;
using GMForce.Emails.Tests.Injection.Modules.Sources;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;

namespace GMForce.Emails.Tests.Injection.Modules;

internal sealed class EmailModulesFixture
{
    [TestCaseSource(typeof(RegistrationSource), nameof(RegistrationSource.Cases))]
    public async Task RegisterClientAndSender(RegistrationData row)
    {
        await using var container = ContainerFor(row);

        var registered = RegistrationOutcome.Of(container);

        registered.ShouldEqual(row.Expected);
    }

    private static IContainer ContainerFor(RegistrationData row)
    {
        var builder = new ContainerBuilder();
        _ = builder.RegisterInstance(row.Settings).AsSelf();
        _ = builder.RegisterInstance(A.Fake<IOAuthTokenProvider>());
        _ = builder.RegisterGeneric(typeof(NullLogger<>)).As(typeof(ILogger<>));
        _ = builder.RegisterModule(row.Module);
        return builder.Build();
    }
}
