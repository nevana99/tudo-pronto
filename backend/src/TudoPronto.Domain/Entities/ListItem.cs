using TudoPronto.Domain.Enums;

namespace TudoPronto.Domain.Entities;

public sealed class ListItem
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid ListId { get; set; }
    public HouseholdList? List { get; set; }
    public required string Title { get; set; }
    public string? Notes { get; set; }
    public int Quantity { get; set; } = 1;
    public ListItemStatus Status { get; set; } = ListItemStatus.Pending;
    public Guid CreatedById { get; set; }
    public User? CreatedBy { get; set; }
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
}
