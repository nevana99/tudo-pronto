using Microsoft.EntityFrameworkCore;
using TudoPronto.Domain.Entities;

namespace TudoPronto.Application.Common;

public interface IAppDbContext
{
    DbSet<User> Users { get; }
    DbSet<HouseholdList> Lists { get; }
    DbSet<ListShare> Shares { get; }
    DbSet<ListItem> Items { get; }
    DbSet<ItemComment> Comments { get; }
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
