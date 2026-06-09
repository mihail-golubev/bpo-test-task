namespace BpoTestTask.Application.Users.Models;

public class CustomerDto
{
    public Guid Id { get; set; }
    public string Email { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string? LegalAddress { get; set; }
    public IReadOnlyList<string> Permissions { get; set; } = [];
}
