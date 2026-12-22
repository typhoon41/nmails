using GMForce.Emails.Tests.Injection.Modules.Outcomes;
using Module = Autofac.Module;

namespace GMForce.Emails.Tests.Injection.Modules.Sources;

internal sealed record RegistrationData(Module Module, BaseSmtpSettings Settings, RegistrationOutcome Expected);
