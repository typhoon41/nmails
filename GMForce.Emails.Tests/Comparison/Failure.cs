namespace GMForce.Emails.Tests.Comparison;

/// <summary>Runs an act that is expected to fail, so a test can compare what the failure says.</summary>
internal static class Failure
{
    internal static async Task<TException?> Of<TException>(Func<Task> act) where TException : Exception
    {
        try
        {
            await act();
            return null;
        }
        catch (TException exception)
        {
            return exception;
        }
    }
}
