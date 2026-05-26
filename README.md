# GMForce.Emails

Mail utilities for .NET-based applications. Provides SMTP email sending, OAuth2 authentication, a file-based stub for local development, and an HTML template system — all wired together via Autofac modules.

## Installation

```
dotnet add package GMForce.Emails
```

## Configuration

### Basic SMTP (username + password)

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

### OAuth2

Bind `OAuthSettings` from your `appsettings.json` (no `Password` field — credentials come from `IOAuthTokenProvider`):

```json
{
  "OAuthSettings": {
    "Server": "smtp.office365.com",
    "Port": 587,
    "Username": "noreply@example.com",
    "FromDescription": "Example App",
    "UsePickupDirectory": false,
    "PickupDirectoryLocation": ""
  }
}
```

Implement `IOAuthTokenProvider` in your application to supply access tokens:

```csharp
public class AzureTokenProvider(ITokenAcquisition tokenAcquisition) : IOAuthTokenProvider
{
    public async Task<string> GetAccessTokenAsync() =>
        await tokenAcquisition.GetAccessTokenForAppAsync("https://outlook.office365.com/.default");
}
```

Register the provider alongside the module:

```csharp
builder.RegisterType<AzureTokenProvider>().As<IOAuthTokenProvider>().InstancePerLifetimeScope();
builder.RegisterModule(new OAuthEmailModule(withTemplateSender: true));
```

Set `UsePickupDirectory: true` during local development on either settings type — emails are written as `.eml` files to `PickupDirectoryLocation` instead of being sent over SMTP.

## Registration (Autofac)

Use `EmailModule` for username/password auth, `OAuthEmailModule` for OAuth2. Both have identical constructor signatures:

```csharp
// Basic auth
builder.RegisterModule(new EmailModule(withTemplateSender: true));

// OAuth2
builder.RegisterModule(new OAuthEmailModule(withTemplateSender: true));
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

Both modules resolve their respective settings record from the Autofac container and register:

| Settings | `UsePickupDirectory` | Registered client |
|---|---|---|
| `SmtpSettings` | false | `EmailClient` (StartTLS + password) |
| `SmtpSettings` | true | `EmailClientStub` (writes .eml files) |
| `OAuthSettings` | false | `OAuthEmailClient` (StartTLS + XOAUTH2) |
| `OAuthSettings` | true | `EmailClientStub` (writes .eml files) |
