using Microsoft.EntityFrameworkCore;
using TudoPronto.Application.Common;
using TudoPronto.Domain.Entities;
using TudoPronto.Domain.Enums;

namespace TudoPronto.Application.Lists;

public sealed class ListService(IAppDbContext db)
{
    public Task<List<ListSummary>> GetMineAsync(Guid userId, CancellationToken ct = default)
    {
        return db.Lists
            .AsNoTracking()
            .Where(list => list.OwnerId == userId || list.Shares.Any(share => share.ViewerId == userId))
            .OrderBy(list => list.Type)
            .ThenBy(list => list.Title)
            .Select(list => new ListSummary(
                list.Id,
                list.Title,
                list.Type,
                list.OwnerId == userId,
                list.Items.Count(item => item.Status != ListItemStatus.Done && item.Status != ListItemStatus.Bought),
                list.Items.Count(item => item.Status == ListItemStatus.Done || item.Status == ListItemStatus.Bought)))
            .ToListAsync(ct);
    }

    public async Task<Result<ListSummary>> CreateAsync(CreateListRequest request, Guid userId, CancellationToken ct = default)
    {
        var list = new HouseholdList
        {
            Title = request.Title.Trim(),
            Type = request.Type,
            OwnerId = userId
        };

        db.Lists.Add(list);
        await db.SaveChangesAsync(ct);
        return Result<ListSummary>.Ok(new ListSummary(list.Id, list.Title, list.Type, true, 0, 0));
    }

    public Task<bool> CanAccessAsync(Guid listId, Guid userId, CancellationToken ct = default)
    {
        return db.Lists.AnyAsync(list => list.Id == listId && (list.OwnerId == userId || list.Shares.Any(share => share.ViewerId == userId)), ct);
    }
}
