using Microsoft.EntityFrameworkCore;
using TudoPronto.Application.Common;

namespace TudoPronto.Application.Users;

public sealed class UserService(IAppDbContext db)
{
    public Task<List<UserSummary>> SearchAsync(string query, Guid currentUserId, CancellationToken ct = default)
    {
        query = query.Trim().ToLowerInvariant();
        return db.Users
            .Where(user => user.Id != currentUserId && (user.UserName.Contains(query) || user.Name.ToLower().Contains(query)))
            .OrderBy(user => user.Name)
            .Take(10)
            .Select(user => new UserSummary(user.Id, user.Name, user.UserName))
            .ToListAsync(ct);
    }
}
