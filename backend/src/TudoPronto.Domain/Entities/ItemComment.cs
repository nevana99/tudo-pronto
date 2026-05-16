namespace TudoPronto.Domain.Entities;

public sealed class ItemComment
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid ItemId { get; set; }
    public ListItem? Item { get; set; }
    public Guid AuthorId { get; set; }
    public User? Author { get; set; }
    public required string Text { get; set; }
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
}
