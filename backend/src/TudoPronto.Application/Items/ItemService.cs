using Microsoft.EntityFrameworkCore;
using TudoPronto.Application.Common;
using TudoPronto.Application.Lists;
using TudoPronto.Domain.Entities;

namespace TudoPronto.Application.Items;

public sealed class ItemService(IAppDbContext db, ListService lists)
{
    public async Task<Result<List<ItemSummary>>> GetByListAsync(Guid listId, Guid userId, CancellationToken ct = default)
    {
        if (!await lists.CanAccessAsync(listId, userId, ct))
        {
            return Result<List<ItemSummary>>.Fail("Voce nao tem acesso a esta lista.");
        }

        var items = await db.Items
            .AsNoTracking()
            .Where(item => item.ListId == listId)
            .OrderBy(item => item.Status)
            .ThenByDescending(item => item.CreatedAtUtc)
            .Select(item => new ItemSummary(item.Id, item.Title, item.Notes, item.Quantity, item.Status, item.CreatedBy!.Name, db.Comments.Count(comment => comment.ItemId == item.Id)))
            .ToListAsync(ct);

        return Result<List<ItemSummary>>.Ok(items);
    }

    public async Task<Result<ItemSummary>> CreateAsync(Guid listId, CreateItemRequest request, Guid userId, CancellationToken ct = default)
    {
        if (!await lists.CanAccessAsync(listId, userId, ct))
        {
            return Result<ItemSummary>.Fail("Voce nao tem acesso a esta lista.");
        }

        var item = new ListItem
        {
            ListId = listId,
            Title = request.Title.Trim(),
            Notes = request.Notes?.Trim(),
            Quantity = Math.Max(1, request.Quantity),
            CreatedById = userId
        };

        db.Items.Add(item);
        await db.SaveChangesAsync(ct);

        var createdBy = await db.Users.Where(user => user.Id == userId).Select(user => user.Name).FirstAsync(ct);
        return Result<ItemSummary>.Ok(new ItemSummary(item.Id, item.Title, item.Notes, item.Quantity, item.Status, createdBy, 0));
    }

    public async Task<Result<bool>> UpdateStatusAsync(Guid itemId, UpdateItemStatusRequest request, Guid userId, CancellationToken ct = default)
    {
        var item = await db.Items.Include(item => item.List).ThenInclude(list => list!.Shares).FirstOrDefaultAsync(item => item.Id == itemId, ct);
        if (item is null || item.List is null || (item.List.OwnerId != userId && item.List.Shares.All(share => share.ViewerId != userId)))
        {
            return Result<bool>.Fail("Voce nao tem acesso a este item.");
        }

        item.Status = request.Status;
        await db.SaveChangesAsync(ct);
        return Result<bool>.Ok(true);
    }
}
