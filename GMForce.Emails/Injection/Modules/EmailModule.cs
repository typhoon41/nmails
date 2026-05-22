using Autofac;
using GMForce.Bricks.Initialization.Injection;
using GMForce.Emails.Clients;
using GMForce.Emails.Contracts;
using GMForce.Emails.Models;
using GMForce.Emails.Services;
using Microsoft.Extensions.Logging;
using Module = Autofac.Module;

namespace GMForce.Emails.Injection.Modules;

public class EmailModule(bool withTemplateSender) : Module
{
    private readonly bool _withTemplateSender = withTemplateSender;

    protected override void Load(ContainerBuilder builder)
    {
        _ = builder.Register(context =>
        {
            var smtpSettings = context.Resolve<SmtpSettings>();

            return smtpSettings.UsePickupDirectory
                ? new EmailClientStub(smtpSettings, context.Resolve<ILogger<EmailClientStub>>())
                : (IEmailClient)new EmailClient(smtpSettings, context.Resolve<ILogger<EmailClient>>());
        }).InstancePerLifetimeScope();

        if (_withTemplateSender)
        {
            builder.DefaultInterfaceRegistration<EmailSender>();
        }
    }
}
