namespace TudoPronto.Application.Sharing;

public sealed record AddViewerRequest(Guid ViewerId);
public sealed record ViewerSummary(Guid Id, string Name, string UserName);
