namespace TudoPronto.Domain.Entities;

public sealed class ListShare
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid ListId { get; set; }
    public HouseholdList? List { get; set; }
    public Guid ViewerId { get; set; }
    public User? Viewer { get; set; }
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
}
