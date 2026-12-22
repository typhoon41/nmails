using System.Net;
using GMForce.Emails.Tests.Clients.Outcomes;

namespace GMForce.Emails.Tests.Clients.Sources;

internal sealed record RefusedTokenData(HttpStatusCode Status, string Answer, RefusalOutcome Expected);
