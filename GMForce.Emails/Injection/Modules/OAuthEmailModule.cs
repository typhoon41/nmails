using Autofac;
using GMForce.Bricks.Initialization.Injection;
using GMForce.Emails.Clients;
using GMForce.Emails.Contracts;
using GMForce.Emails.Models;
using GMForce.Emails.Services;
using Microsoft.Extensions.Logging;
using Module = Autofac.Module;

namespace GMForce.Emails.Injection.Modules;

public class OAuthEmailModule(bool withTemplateSender) : Module
{
    private readonly bool _withTemplateSender = withTemplateSender;

    protected override void Load(ContainerBuilder builder)
    {
        _ = builder.Register(context =>
        {
            var oauthSettings = context.Resolve<OAuthSettings>();

            return oauthSettings.UsePickupDirectory
                ? new EmailClientStub(oauthSettings, context.Resolve<ILogger<EmailClientStub>>())
                : (IEmailClient)new OAuthEmailClient(
                    oauthSettings,
                    context.Resolve<IOAuthTokenProvider>(),
                    context.Resolve<ILogger<OAuthEmailClient>>());
        }).InstancePerLifetimeScope();

        if (_withTemplateSender)
        {
            builder.DefaultInterfaceRegistration<EmailSender>();
        }
    }
}
