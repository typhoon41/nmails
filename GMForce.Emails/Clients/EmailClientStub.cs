using GMForce.Emails;
using GMForce.Emails.Contracts;
using GMForce.Emails.Models;
using Microsoft.Extensions.Logging;

namespace GMForce.Emails.Clients;
public class EmailClientStub(BaseSmtpSettings settings, ILogger<EmailClientStub> logger) : BaseEmailClient(settings, logger), IEmailClient
{
    public async Task Send(EmailMessage email)
    {
        if (!Directory.Exists(Settings.PickupDirectoryLocation))
        {
            _ = Directory.CreateDirectory(Settings.PickupDirectoryLocation);
        }

        using var message = CreateMimeFrom(email);

        var filePath = Path.Combine(Settings.PickupDirectoryLocation, $"{Guid.CreateVersion7()}.eml");
        await message.WriteToAsync(filePath);

        Logger.LogDebug("Email '{Subject}' is written to filesystem: {FilePath}", message.Subject, filePath);
    }
}
