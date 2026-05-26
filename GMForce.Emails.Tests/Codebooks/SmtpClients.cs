namespace GMForce.Emails.Tests;
internal static class SmtpClients
{
    public static SmtpClient Fake() => A.Fake<SmtpClient>();
}
