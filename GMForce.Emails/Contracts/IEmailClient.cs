using GMForce.Emails.Models;

namespace GMForce.Emails.Contracts;

public interface IEmailClient
{
    Task Send(EmailMessage email, CancellationToken cancellationToken = default);
}
