# GMForce.Emails

Email for .NET 11 applications: SMTP with a password or OAuth2, HTML templates, and a stub that writes emails to files
during development, wired together by Autofac modules.

```sh
dotnet add package GMForce.Emails
```

## Upgrading from 0.1

- The package targets `net11.0` only and depends on GMForce.Bricks 1.0 and MailKit 5. MailKit 5 comes with
  `MimeKit.Core`: an application that signs or encrypts emails itself (S/MIME, PGP, DKIM) adds `MimeKit.Cryptography`.
- `IOAuthTokenProvider.GetAccessTokenAsync()` is now `GetAccessToken(CancellationToken cancellationToken = default)`.
- `IEmailClient.Send`, `ISendEmailTemplate.Send` and `BaseEmailTemplate.GenerateEmailContent` take an optional
  `CancellationToken`. Callers need no change; implementations and overrides add the parameter.
- `EmailMessage.To` is an `IReadOnlyCollection<string>`, copied when the message is created.
- `GoogleAccessToken` is no longer public.
- `EmailClientStub` names its files with a version 7 GUID instead of the clock's ticks. They still sort by time.
- Swashbuckle, EF Core and the other packages 0.1 pinned are no longer direct dependencies. Reference those you use.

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

Bind `OAuthSettings` from your `appsettings.json` (no `Password` field: credentials come from `IOAuthTokenProvider`):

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

Implement `IOAuthTokenProvider` in your application to supply access tokens. It is asked for one on every email, so it
should cache them:

```csharp
public class AzureTokenProvider(ITokenAcquisition tokenAcquisition) : IOAuthTokenProvider
{
    public async Task<string> GetAccessToken(CancellationToken cancellationToken = default) =>
        await tokenAcquisition.GetAccessTokenForAppAsync("https://outlook.office365.com/.default");
}
```

Register the provider alongside the module:

```csharp
builder.RegisterType<AzureTokenProvider>().As<IOAuthTokenProvider>().InstancePerLifetimeScope();
builder.RegisterModule(new OAuthEmailModule(withTemplateSender: true));
```

#### Gmail

`GoogleTokenProvider` is a ready-made `IOAuthTokenProvider` for Gmail (`smtp.gmail.com`, port 587). Google issues no
token from a client ID and secret alone, so it exchanges a refresh token for a one-hour access token and reuses that
until a minute before it expires. It resolves `IHttpClientFactory`, so the host must register it (`services.AddHttpClient()`,
with the service collection populated into Autofac). Register the provider as a single instance so the token is shared:

```csharp
builder.Register(context => new GoogleTokenProvider(
        new GoogleOAuthSettings(clientId, clientSecret, refreshToken),
        context.Resolve<IHttpClientFactory>(),
        TimeProvider.System))
    .As<IOAuthTokenProvider>()
    .SingleInstance();
```

To get the refresh token once:

1. Google Cloud console → OAuth consent screen: set the publishing status to **In production**. In Testing, Google
   expires refresh tokens after 7 days. An unverified app only shows a warning when you consent with your own account.
2. Create an OAuth client of type **Web application** with the authorized redirect URI
   `https://developers.google.com/oauthplayground`.
3. In the [OAuth Playground](https://developers.google.com/oauthplayground), open the settings (gear icon), tick
   "Use your own OAuth credentials" and enter the client ID and secret. Authorize the scope `https://mail.google.com/`
   while signed in as the sending Gmail account, then exchange the code. Keep the refresh token as a secret.

### Local development

Set `UsePickupDirectory: true` on either settings type: emails are written as `.eml` files to `PickupDirectoryLocation`
instead of being sent over SMTP.

## Registration (Autofac)

Use `EmailModule` for username/password auth, `OAuthEmailModule` for OAuth2. Both have identical constructor signatures:

```csharp
// Basic auth
builder.RegisterModule(new EmailModule(withTemplateSender: true));

// OAuth2
builder.RegisterModule(new OAuthEmailModule(withTemplateSender: true));
```

Pass `withTemplateSender: false` if you only need raw `IEmailClient` without the higher-level `EmailSender`.

Both modules resolve their settings record from the container and register:

| Settings | `UsePickupDirectory` | Registered client |
|---|---|---|
| `SmtpSettings` | false | `EmailClient` (StartTLS + password) |
| `SmtpSettings` | true | `EmailClientStub` (writes .eml files) |
| `OAuthSettings` | false | `OAuthEmailClient` (StartTLS + XOAUTH2) |
| `OAuthSettings` | true | `EmailClientStub` (writes .eml files) |

## Sending a plain email

Inject `IEmailClient` directly for low-level sending:

```csharp
public class MyService(IEmailClient emailClient)
{
    public Task Notify(string address, CancellationToken cancellationToken) =>
        emailClient.Send(new EmailMessage("Hello", "<p>Welcome!</p>", [address]), cancellationToken);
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
        ["{{Name}}"] = WebUtility.HtmlEncode(recipientName)
    };
}
```

```csharp
public class WelcomeService(ISendEmailTemplate sender)
{
    public Task SendWelcome(string email, string name, CancellationToken cancellationToken) =>
        sender.Send(email, new WelcomeEmailTemplate(name), "Welcome aboard!", cancellationToken);
}
```

`BaseEmailTemplate.GenerateEmailContent()` reads the HTML file from disk and replaces each key with its value exactly as
given, so HTML-encode anything a user typed.

## Code analysis

`Deployment/code-analysis.yml` runs the shared
[toolkit analysis](https://github.com/typhoon41/toolkit/blob/main/analysis/README.md) on a schedule. Findings are in
[GitHub code scanning](https://github.com/typhoon41/nmails/security/code-scanning) and
[SonarQube Cloud](https://sonarcloud.io/dashboard?id=typhoon41_nmails), and each Azure DevOps run that analyses the code has
a summary and the test coverage. Weekly and manual runs add a mutation report; a week without code changes is skipped.

## Releases

Every release is listed on [GitHub releases](https://github.com/typhoon41/nmails/releases) with notes generated from
the commit messages. A release happens when a merged pull request bumps `<Version>` in
`GMForce.Emails/GMForce.Emails.csproj`; see the
[commit convention](https://github.com/typhoon41/toolkit/blob/main/release/docs/CONTRIBUTING.md).
