using Microsoft.EntityFrameworkCore;
using PinionVoting.API.Models;

namespace PinionVoting.API.Data;

public class VotingDbContext : DbContext
{
    public VotingDbContext(DbContextOptions<VotingDbContext> options) : base(options)
    {
    }

    public DbSet<User> Users { get; set; }
    public DbSet<UserRole> UserRoles { get; set; }
    public DbSet<Bill> Bills { get; set; }
    public DbSet<BillOption> BillOptions { get; set; }
    public DbSet<Vote> Votes { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.UserId);
            entity.Property(e => e.EntraObjectId).HasMaxLength(100).IsRequired();
            entity.Property(e => e.Email).HasMaxLength(256).IsRequired();
            entity.Property(e => e.DisplayName).HasMaxLength(100);
            entity.Property(e => e.IdentityProvider).HasMaxLength(50);
            entity.Property(e => e.CreatedAt).IsRequired();
            entity.Property(e => e.IsActive).HasDefaultValue(true);

            entity.HasIndex(e => e.EntraObjectId).IsUnique();
            entity.HasIndex(e => e.Email).IsUnique();
        });

        modelBuilder.Entity<UserRole>(entity =>
        {
            entity.HasKey(e => e.UserRoleId);
            entity.Property(e => e.Role).HasMaxLength(50).IsRequired();
            entity.Property(e => e.AssignedAt).IsRequired();

            entity.HasOne(e => e.User)
                .WithMany(u => u.UserRoles)
                .HasForeignKey(e => e.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasIndex(e => new { e.UserId, e.Role }).IsUnique();
            entity.HasIndex(e => e.UserId);
        });

        modelBuilder.Entity<Bill>(entity =>
        {
            entity.HasKey(e => e.BillId);
            entity.Property(e => e.Title).HasMaxLength(200).IsRequired();
            entity.Property(e => e.Description).HasMaxLength(1000);
            entity.Property(e => e.IsActive).HasDefaultValue(true);
        });

        modelBuilder.Entity<BillOption>(entity =>
        {
            entity.HasKey(e => e.OptionId);
            entity.Property(e => e.OptionText).HasMaxLength(100).IsRequired();
            entity.Property(e => e.DisplayOrder).HasDefaultValue(0);

            entity.HasOne(e => e.Bill)
                .WithMany(b => b.BillOptions)
                .HasForeignKey(e => e.BillId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasIndex(e => e.BillId);
        });

        modelBuilder.Entity<Vote>(entity =>
        {
            entity.HasKey(e => e.VoteId);
            entity.Property(e => e.VoteHash).HasMaxLength(64).IsRequired();
            entity.Property(e => e.VotedAt).IsRequired();

            entity.HasOne(e => e.Bill)
                .WithMany(b => b.Votes)
                .HasForeignKey(e => e.BillId)
                .OnDelete(DeleteBehavior.NoAction);

            entity.HasOne(e => e.BillOption)
                .WithMany(o => o.Votes)
                .HasForeignKey(e => e.OptionId)
                .OnDelete(DeleteBehavior.NoAction);

            entity.HasIndex(e => e.VoteHash).IsUnique();
            entity.HasIndex(e => e.BillId);
            entity.HasIndex(e => e.OptionId);
        });
    }
}
