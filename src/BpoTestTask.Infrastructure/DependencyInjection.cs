using BpoTestTask.Application.Common.Interfaces;
using BpoTestTask.Domain.Entities;
using BpoTestTask.Infrastructure.Auth;
using BpoTestTask.Infrastructure.Email;
using BpoTestTask.Infrastructure.Persistence;
using BpoTestTask.Infrastructure.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace BpoTestTask.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddHttpContextAccessor();
        services.AddScoped<ICurrentUserService, CurrentUserService>();
        services.AddSingleton<IDateTimeProvider, DateTimeProvider>();
        services.AddScoped<IPasswordHasher<User>, PasswordHasher<User>>();
        services.AddScoped<IJwtTokenService, JwtTokenService>();

        services.Configure<SmtpSettings>(configuration.GetSection(SmtpSettings.SectionName));
        RegisterEmailService(services, configuration);

        services.AddDbContext<AppDbContext>(options =>
            options.UseNpgsql(configuration.GetConnectionString("DefaultConnection")));

        services.AddScoped<IUnitOfWork, UnitOfWork>();

        services.AddJwtAuthentication(configuration);

        return services;
    }

    private static void RegisterEmailService(IServiceCollection services, IConfiguration configuration)
    {
        var smtpEnabled = configuration.GetValue<bool>($"{SmtpSettings.SectionName}:Enabled");

        if (smtpEnabled)
            services.AddScoped<IEmailService, SmtpEmailService>();
        else
            services.AddScoped<IEmailService, LoggingEmailService>();
    }
}
