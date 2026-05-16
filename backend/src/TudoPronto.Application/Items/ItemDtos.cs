using TudoPronto.Domain.Enums;

namespace TudoPronto.Application.Items;

public sealed record CreateItemRequest(string Title, string? Notes, int Quantity);
public sealed record UpdateItemStatusRequest(ListItemStatus Status);
public sealed record ItemSummary(Guid Id, string Title, string? Notes, int Quantity, ListItemStatus Status, string CreatedBy, int CommentCount);
