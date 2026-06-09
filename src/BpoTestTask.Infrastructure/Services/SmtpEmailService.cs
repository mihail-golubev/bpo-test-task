using BpoTestTask.Application.Common.Interfaces;
using BpoTestTask.Infrastructure.Email;
using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using MimeKit;

namespace BpoTestTask.Infrastructure.Services;

public class SmtpEmailService(IOptions<SmtpSettings> options, ILogger<SmtpEmailService> logger) : IEmailService
{
    public async Task SendCredentialsAsync(string email, string password, CancellationToken cancellationToken = default)
    {
        var settings = options.Value;

        var message = new MimeMessage();
        message.From.Add(new MailboxAddress(settings.FromName, settings.FromEmail));
        message.To.Add(MailboxAddress.Parse(email));
        message.Subject = "Доступ к системе BpoTestTask";
        message.Body = new TextPart("plain")
        {
            Text =
                $"Здравствуйте!\n\n" +
                $"Для вас создан аккаунт в системе оптовых закупок.\n\n" +
                $"Логин: {email}\n" +
                $"Пароль: {password}\n\n" +
                $"Рекомендуем сменить пароль после первого входа."
        };

        using var client = new SmtpClient();
        var secureSocketOptions = settings.UseSsl
            ? SecureSocketOptions.StartTls
            : SecureSocketOptions.None;

        await client.ConnectAsync(settings.Host, settings.Port, secureSocketOptions, cancellationToken);

        if (!string.IsNullOrWhiteSpace(settings.Username))
            await client.AuthenticateAsync(settings.Username, settings.Password, cancellationToken);

        await client.SendAsync(message, cancellationToken);
        await client.DisconnectAsync(true, cancellationToken);

        logger.LogInformation("Credentials email sent via SMTP to {Email}", email);
    }
}
