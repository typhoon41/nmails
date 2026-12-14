namespace GMForce.Emails.Tests.Fakes;

/// <summary>A clock that stands still until a test moves it forward.</summary>
internal sealed class MovableClock : TimeProvider
{
    private DateTimeOffset _now = new(2026, 12, 14, 10, 0, 0, TimeSpan.Zero);

    public override DateTimeOffset GetUtcNow()
    {
        return _now;
    }

    public void Advance(TimeSpan elapsed)
    {
        _now += elapsed;
    }
}
