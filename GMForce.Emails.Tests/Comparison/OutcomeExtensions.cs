namespace GMForce.Emails.Tests.Comparison;

/// <summary>The single assertion of every test: whole outcomes compared once.</summary>
internal static class OutcomeExtensions
{
    extension<T>(T actual)
    {
        public void ShouldEqual(T expected) => Assert.That(actual, Is.EqualTo(expected).UsingPropertiesComparer());
    }

    extension(Action act)
    {
        public void ShouldThrow<TException>() where TException : Exception => Assert.That(act, Throws.TypeOf<TException>());
    }

    extension(Func<Task> act)
    {
        public void ShouldBeCancelled() => Assert.That(act, Throws.InstanceOf<OperationCanceledException>());
    }
}
