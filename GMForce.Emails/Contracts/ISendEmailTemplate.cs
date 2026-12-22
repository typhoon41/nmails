using GMForce.Emails.Models;

namespace GMForce.Emails.Contracts;

public interface ISendEmailTemplate
{
    Task Send(string emailAddress, BaseEmailTemplate emailTemplate, string title, CancellationToken cancellationToken = default);
}
