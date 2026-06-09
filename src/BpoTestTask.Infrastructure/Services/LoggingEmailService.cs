using BpoTestTask.Application.Common.Interfaces;
using Microsoft.Extensions.Logging;

namespace BpoTestTask.Infrastructure.Services;

public class LoggingEmailService(ILogger<LoggingEmailService> logger) : IEmailService
{
    public Task SendCredentialsAsync(string email, string password, CancellationToken cancellationToken = default)
    {
        logger.LogWarning(
            "NEW CUSTOMER CREDENTIALS | Email: {Email} | Password: {Password}",
            email,
            password);

        return Task.CompletedTask;
    }
}
