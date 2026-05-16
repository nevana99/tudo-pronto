using TudoPronto.Domain.Enums;

namespace TudoPronto.Domain.Entities;

public sealed class HouseholdList
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public required string Title { get; set; }
    public HouseholdListType Type { get; set; }
    public Guid OwnerId { get; set; }
    public User? Owner { get; set; }
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public ICollection<ListShare> Shares { get; set; } = [];
    public ICollection<ListItem> Items { get; set; } = [];
}
