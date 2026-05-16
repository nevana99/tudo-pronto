using Microsoft.EntityFrameworkCore;
using TudoPronto.Application.Common;
using TudoPronto.Domain.Entities;

namespace TudoPronto.Application.Sharing;

public sealed class ShareService(IAppDbContext db)
{
    public async Task<Result<bool>> AddViewerAsync(Guid listId, AddViewerRequest request, Guid ownerId, CancellationToken ct = default)
    {
        var list = await db.Lists.Include(list => list.Shares).FirstOrDefaultAsync(list => list.Id == listId, ct);
        if (list is null || list.OwnerId != ownerId)
        {
            return Result<bool>.Fail("Apenas o dono pode adicionar visualizadores.");
        }

        if (request.ViewerId == ownerId)
        {
            return Result<bool>.Fail("O dono ja tem acesso a lista.");
        }

        if (list.Shares.Any(share => share.ViewerId == request.ViewerId))
        {
            return Result<bool>.Ok(true);
        }

        db.Shares.Add(new ListShare { ListId = listId, ViewerId = request.ViewerId });
        await db.SaveChangesAsync(ct);
        return Result<bool>.Ok(true);
    }

    public Task<List<ViewerSummary>> GetViewersAsync(Guid listId, Guid ownerId, CancellationToken ct = default)
    {
        return db.Shares
            .AsNoTracking()
            .Where(share => share.ListId == listId && share.List!.OwnerId == ownerId)
            .Select(share => new ViewerSummary(share.ViewerId, share.Viewer!.Name, share.Viewer.UserName))
            .ToListAsync(ct);
    }
}
