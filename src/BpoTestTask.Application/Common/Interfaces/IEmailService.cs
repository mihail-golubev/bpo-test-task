namespace BpoTestTask.Application.Common.Interfaces;

public interface IEmailService
{
    Task SendCredentialsAsync(string email, string password, CancellationToken cancellationToken = default);
}
