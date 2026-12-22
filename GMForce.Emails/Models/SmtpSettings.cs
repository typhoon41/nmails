namespace GMForce.Emails.Models;

public record SmtpSettings : BaseSmtpSettings
{
    public string Password { get; set; } = string.Empty;
}
