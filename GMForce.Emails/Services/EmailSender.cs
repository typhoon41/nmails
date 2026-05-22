using GMForce.Bricks.Logging.Contracts;
using GMForce.Emails.Contracts;
using GMForce.Emails.Models;

namespace GMForce.Emails.Services;

public class EmailSender(IEmailClient emailService) : ISendEmailTemplate, ISendEmail
{
    private readonly IEmailClient _emailService = emailService;

    public async Task Send(string emailAddress, BaseEmailTemplate emailTemplate, string title)
    {
        var message = new EmailMessage(title, await emailTemplate.GenerateEmailContent(), new[] { emailAddress });
        await _emailService.Send(message);
    }

    public async Task Send(string emailAddress, string title, string content)
    {
        var message = new EmailMessage(title, content, new[] { emailAddress });
        await _emailService.Send(message);
    }
}
