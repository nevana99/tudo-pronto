using Microsoft.EntityFrameworkCore;
using TudoPronto.Application.Common;
using TudoPronto.Application.Lists;
using TudoPronto.Domain.Entities;

namespace TudoPronto.Application.Comments;

public sealed class CommentService(IAppDbContext db, ListService lists)
{
    public async Task<Result<List<CommentSummary>>> GetByItemAsync(Guid itemId, Guid userId, CancellationToken ct = default)
    {
        var listId = await db.Items.Where(item => item.Id == itemId).Select(item => item.ListId).FirstOrDefaultAsync(ct);
        if (listId == Guid.Empty || !await lists.CanAccessAsync(listId, userId, ct))
        {
            return Result<List<CommentSummary>>.Fail("Voce nao tem acesso a este item.");
        }

        var comments = await db.Comments
            .AsNoTracking()
            .Where(comment => comment.ItemId == itemId)
            .OrderBy(comment => comment.CreatedAtUtc)
            .Select(comment => new CommentSummary(comment.Id, comment.Text, comment.Author!.Name, comment.CreatedAtUtc))
            .ToListAsync(ct);

        return Result<List<CommentSummary>>.Ok(comments);
    }

    public async Task<Result<CommentSummary>> CreateAsync(Guid itemId, CreateCommentRequest request, Guid userId, CancellationToken ct = default)
    {
        var listId = await db.Items.Where(item => item.Id == itemId).Select(item => item.ListId).FirstOrDefaultAsync(ct);
        if (listId == Guid.Empty || !await lists.CanAccessAsync(listId, userId, ct))
        {
            return Result<CommentSummary>.Fail("Voce nao tem acesso a este item.");
        }

        var comment = new ItemComment
        {
            ItemId = itemId,
            AuthorId = userId,
            Text = request.Text.Trim()
        };

        db.Comments.Add(comment);
        await db.SaveChangesAsync(ct);

        var author = await db.Users.Where(user => user.Id == userId).Select(user => user.Name).FirstAsync(ct);
        return Result<CommentSummary>.Ok(new CommentSummary(comment.Id, comment.Text, author, comment.CreatedAtUtc));
    }
}
