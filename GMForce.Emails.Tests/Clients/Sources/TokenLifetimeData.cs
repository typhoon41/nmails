namespace GMForce.Emails.Tests.Clients.Sources;

internal sealed record TokenLifetimeData(TimeSpan Elapsed, int ExpectedRequests);
