using TudoPronto.Domain.Enums;

namespace TudoPronto.Application.Lists;

public sealed record CreateListRequest(string Title, HouseholdListType Type);
public sealed record ListSummary(Guid Id, string Title, HouseholdListType Type, bool IsOwner, int PendingCount, int DoneCount);
