namespace TudoPronto.Domain.Entities;

public sealed class User
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public required string Name { get; set; }
    public required string UserName { get; set; }
    public required string PasswordHash { get; set; }
    public required string SecretQuestion { get; set; }
    public required string SecretAnswerHash { get; set; }
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
}
