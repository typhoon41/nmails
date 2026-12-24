# AGENTS.md

This file provides guidance to agents when working with code in this repository.

## What this is

`GMForce.Emails`: a NuGet library that sends email from .NET 11 applications over SMTP, with a password or OAuth2,
from HTML templates, and to files during development. It is consumed by other projects and is not a runnable
application itself.

NuGet: `https://www.nuget.org/packages/GMForce.Emails`
Repo: `https://github.com/typhoon41/nmails`

## Commands

```sh
dotnet restore --locked-mode                          # fails when a packages.lock.json is out of date
dotnet build --configuration Release --no-restore     # warnings are errors
dotnet test --configuration Release --no-build        # NUnit, GMForce.Emails.Tests
dotnet pack GMForce.Emails --configuration Release    # local check only; CI packs the release
```

CI runs the same restore, build and test (`Deployment/Templates/build.yaml`) before the toolkit packs the package.
After a package change, run `dotnet restore` and commit both lock files.

## Architecture

```
GMForce.Emails/
├── BaseEmailClient.cs  Builds the MIME message and owns the SMTP flow (StartTLS, sign in, send, disconnect, log)
├── EmailClient.cs      Signs in with a username and password (SmtpSettings)
├── Clients/            OAuthEmailClient (XOAUTH2), EmailClientStub (.eml files), GoogleTokenProvider (Gmail tokens)
├── Contracts/          IEmailClient, ISendEmailTemplate, IOAuthTokenProvider
├── Injection/Modules/  EmailModule and OAuthEmailModule for Autofac
├── Models/             EmailMessage, BaseEmailTemplate and the settings records
└── Services/           EmailSender: ISendEmailTemplate and Bricks' ISendEmail on top of IEmailClient
GMForce.Emails.Tests/   Fixtures mirroring the library folders, with Sources/ and Outcomes/ beside them,
                        Arrangement/ (builders, code books) and the ShouldEqual comparison in Comparison/.
                        Collaborators are faked with FakeItEasy; no test opens a network connection.
```

- **Choosing a client**: both modules resolve their settings record from the container. `UsePickupDirectory` registers
  `EmailClientStub` instead of the real client, so no code changes between environments.
- **Tokens**: `OAuthEmailClient` asks `IOAuthTokenProvider` for a token on every email, so a provider caches its own.
  `GoogleTokenProvider` reuses one until a minute before it expires and must be a single instance.
- **Templates**: `BaseEmailTemplate` replaces tokens as plain text and does not HTML-encode the values.
- **MailKit 5** depends on `MimeKit.Core`, without S/MIME, PGP or DKIM.

## Editing

- Every public type and member is API of a published package. Renaming, removing or changing the behavior of one, or
  dropping a target framework, is a breaking change (`feat!:` / `fix!:`), released as a major version.
- Code and tests follow the `code-design`, `dotnet`, `testing` and `nunit` skills of the `conventions@toolkit` plugin.
  `.editorconfig` and the analyzers (every rule on, warnings as errors, banned symbols) enforce the style.
- `Directory.Build.props` below its project values, `Directory.Build.targets`, `.editorconfig` and `BannedSymbols*.txt`
  come from the toolkit template: change them there and run `/conventions:dotnet-build` here.
- Package versions live only in `Directory.Packages.props`.

## Code analysis

`Deployment/code-analysis.yml` only configures the shared template in
[toolkit `analysis/`](https://github.com/typhoon41/toolkit/blob/main/analysis/README.md), which documents the tools, the
parameters and where results show. It runs daily when `main` changed and weekly when code changed in the last 7 days.
Change a tool or its version in toolkit, not here. Mutation testing there covers only code changed in the last 7 days
and code covered by changed tests; `dotnet stryker` in `GMForce.Emails.Tests` runs it on the whole library. SonarQube
Cloud runs on `main` only.

## Releasing

Released through the toolkit `release/` tooling (github.com/typhoon41/toolkit), configured by `release.json` and
`Deployment/azure-pipelines.yml`. Commit and PR conventions and the version-bump flow are owned by the
`conventional-commits` and `toolkit-release` skills of the `conventions@toolkit` plugin; follow them instead of a copy
here. In short: bump `<Version>` in `GMForce.Emails/GMForce.Emails.csproj` through a PR; after approval the pipeline
publishes to nuget.org and creates the `v<version>` tag and GitHub release.
