using BpoTestTask.Application.Common.Interfaces;

namespace BpoTestTask.Infrastructure.Services;

public class DateTimeProvider : IDateTimeProvider
{
    public DateTime UtcNow => DateTime.UtcNow;
}
