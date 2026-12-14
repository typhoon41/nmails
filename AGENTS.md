## Overview

`GMForce.Emails` is a .NET 10 NuGet library that provides SMTP email sending with template support. It is published to NuGet.org via Azure Pipelines.

## Commands

```bash
# Restore packages (lock file enforced)
dotnet restore -p:NEmailsRuntime=win-x64

# Build
dotnet build --configuration Release --no-restore

# Pack NuGet package
dotnet pack --configuration Release -p:Version=<version>
```

Run the tests with `dotnet test`. CI doesn't run them yet (the step is commented out in `Deployment/Templates/build.yaml`).

## Architecture

### Core sending pipeline

- `IEmailClient` — single method `Task Send(EmailMessage email)`
- `BaseEmailClient` — shared `CreateMimeFrom(EmailMessage)` that builds a `MimeMessage` (HTML body, `FromDescription` as display name)
- `EmailClient` — real implementation; connects via MailKit over StartTLS, authenticates, sends
- `EmailClientStub` — dev/local implementation; writes `.eml` files to `SmtpSettings.PickupDirectoryLocation` instead of sending
- `OAuthEmailClient` — signs in with XOAUTH2, using an access token from `IOAuthTokenProvider`
- `GoogleTokenProvider` — `IOAuthTokenProvider` for Gmail: exchanges a refresh token (`GoogleOAuthSettings`) at Google's token endpoint and caches the access token until a minute before it expires

### Configuration

`SmtpSettings` is a record with SMTP credentials. Setting `UsePickupDirectory = true` makes `EmailModule` register `EmailClientStub` instead of `EmailClient` — no code change needed to switch between real and stub sending.

### Template system

`BaseEmailTemplate` — abstract base for HTML email templates. Concrete subclasses provide a `TemplatePath` (file on disk) and a `Replacements` dictionary for token substitution. `EmailSender` calls `GenerateEmailContent()` before building the `EmailMessage`.

### Higher-level service

`EmailSender` implements both `ISendEmailTemplate` (renders a `BaseEmailTemplate` then sends) and `ISendEmail` (sends raw HTML string). It wraps `IEmailClient`.

### DI registration (Autofac)

`EmailModule(bool withTemplateSender)` — pass `true` to also register `EmailSender` against its interfaces. The module automatically picks `EmailClient` vs `EmailClientStub` based on `SmtpSettings.UsePickupDirectory`.

## Build constraints

- `TreatWarningsAsErrors` and `EnforceCodeStyleInBuild` are enabled globally (`Directory.Build.props`) — all warnings must be resolved.
- Package versions are managed centrally in `Directory.Packages.props`; never specify a version in the `.csproj`.
- Lock file is enforced (`RestorePackagesWithLockFile=true`); run `dotnet restore` after any package change to update `packages.lock.json`.

## Testing conventions

Tests use NUnit + Shouldly + FakeItEasy + Verify.NUnit. See `.agents/skills/unit-test/SKILL.md` for the full conventions (AAA with blank lines, no `Assert.*`, `internal sealed` fixture classes with `Fixture` suffix, builders/codebooks in separate files).
