namespace TudoPronto.Application.Comments;

public sealed record CreateCommentRequest(string Text);
public sealed record CommentSummary(Guid Id, string Text, string Author, DateTime CreatedAtUtc);
