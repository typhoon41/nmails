# GMForce.Emails

Mail utilities for .NET-based applications. Provides SMTP email sending, a file-based stub for local development, and an HTML template system — all wired together via an Autofac module.

## Installation

```
dotnet add package GMForce.Emails
```

## Configuration

Bind `SmtpSettings` from your `appsettings.json`:

```json
{
  "SmtpSettings": {
    "Server": "smtp.example.com",
    "Port": 587,
    "Username": "noreply@example.com",
    "Password": "...",
    "FromDescription": "Example App",
    "UsePickupDirectory": false,
    "PickupDirectoryLocation": ""
  }
}
```

Set `UsePickupDirectory: true` during local development — emails are written as `.eml` files to `PickupDirectoryLocation` instead of being sent over SMTP. No code change required.

## Registration (Autofac)

```csharp
builder.RegisterModule(new EmailModule(withTemplateSender: true));
```

Pass `withTemplateSender: false` if you only need raw `IEmailClient` without the higher-level `EmailSender`.

## Sending a plain email

Inject `IEmailClient` directly for low-level sending:

```csharp
public class MyService(IEmailClient emailClient)
{
    public async Task Notify(string address)
    {
        var message = new EmailMessage(
            subject: "Hello",
            content: "<p>Welcome!</p>",
            to: new[] { address }
        );
        await emailClient.Send(message);
    }
}
```

## Sending with a template

Inject `ISendEmailTemplate` (or `ISendEmail` for raw HTML strings) and implement `BaseEmailTemplate`:

```csharp
public class WelcomeEmailTemplate(string recipientName) : BaseEmailTemplate
{
    protected override string TemplatePath => "Templates/Welcome.html";

    protected override IDictionary<string, string> Replacements => new Dictionary<string, string>
    {
        { "{{Name}}", recipientName }
    };
}
```

```csharp
public class WelcomeService(ISendEmailTemplate sender)
{
    public async Task SendWelcome(string email, string name)
    {
        await sender.Send(email, new WelcomeEmailTemplate(name), "Welcome aboard!");
    }
}
```

`BaseEmailTemplate.GenerateEmailContent()` reads the HTML file from disk and applies the `Replacements` dictionary as plain string substitutions.

## How client selection works

`EmailModule` resolves `SmtpSettings` from the Autofac container and registers either:

- `EmailClient` — connects via MailKit over StartTLS and authenticates with the provided credentials
- `EmailClientStub` — writes `.eml` files to `PickupDirectoryLocation`, creating the directory if it does not exist

The selection is driven entirely by `SmtpSettings.UsePickupDirectory`.
