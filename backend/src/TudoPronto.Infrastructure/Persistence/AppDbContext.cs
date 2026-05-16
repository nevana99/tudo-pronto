using Microsoft.EntityFrameworkCore;
using TudoPronto.Application.Common;
using TudoPronto.Domain.Entities;

namespace TudoPronto.Infrastructure.Persistence;

public sealed class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options), IAppDbContext
{
    public static readonly MySqlServerVersion MySqlVersion = new(new Version(8, 0, 36));

    public DbSet<User> Users => Set<User>();
    public DbSet<HouseholdList> Lists => Set<HouseholdList>();
    public DbSet<ListShare> Shares => Set<ListShare>();
    public DbSet<ListItem> Items => Set<ListItem>();
    public DbSet<ItemComment> Comments => Set<ItemComment>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        builder.Entity<User>(entity =>
        {
            entity.HasIndex(user => user.UserName).IsUnique();
            entity.Property(user => user.Name).HasMaxLength(120).IsRequired();
            entity.Property(user => user.UserName).HasMaxLength(40).IsRequired();
            entity.Property(user => user.PasswordHash).HasMaxLength(512).IsRequired();
            entity.Property(user => user.SecretQuestion).HasMaxLength(160).IsRequired();
            entity.Property(user => user.SecretAnswerHash).HasMaxLength(512).IsRequired();
        });

        builder.Entity<HouseholdList>(entity =>
        {
            entity.Property(list => list.Title).HasMaxLength(90).IsRequired();
            entity.HasOne(list => list.Owner).WithMany().HasForeignKey(list => list.OwnerId).OnDelete(DeleteBehavior.Restrict);
        });

        builder.Entity<ListShare>(entity =>
        {
            entity.HasIndex(share => new { share.ListId, share.ViewerId }).IsUnique();
            entity.HasOne(share => share.List).WithMany(list => list.Shares).HasForeignKey(share => share.ListId).OnDelete(DeleteBehavior.Cascade);
            entity.HasOne(share => share.Viewer).WithMany().HasForeignKey(share => share.ViewerId).OnDelete(DeleteBehavior.Cascade);
        });

        builder.Entity<ListItem>(entity =>
        {
            entity.Property(item => item.Title).HasMaxLength(120).IsRequired();
            entity.Property(item => item.Notes).HasMaxLength(280);
            entity.HasOne(item => item.List).WithMany(list => list.Items).HasForeignKey(item => item.ListId).OnDelete(DeleteBehavior.Cascade);
            entity.HasOne(item => item.CreatedBy).WithMany().HasForeignKey(item => item.CreatedById).OnDelete(DeleteBehavior.Restrict);
        });

        builder.Entity<ItemComment>(entity =>
        {
            entity.Property(comment => comment.Text).HasMaxLength(360).IsRequired();
            entity.HasOne(comment => comment.Item).WithMany().HasForeignKey(comment => comment.ItemId).OnDelete(DeleteBehavior.Cascade);
            entity.HasOne(comment => comment.Author).WithMany().HasForeignKey(comment => comment.AuthorId).OnDelete(DeleteBehavior.Restrict);
        });
    }
}
