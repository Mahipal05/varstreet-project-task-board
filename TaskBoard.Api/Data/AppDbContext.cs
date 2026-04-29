using Microsoft.EntityFrameworkCore;
using TaskBoard.Api.Models;

namespace TaskBoard.Api.Data;

public sealed class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Project> Projects => Set<Project>();

    public DbSet<TaskItem> Tasks => Set<TaskItem>();

    public DbSet<Comment> Comments => Set<Comment>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Project>(entity =>
        {
            entity.Property(project => project.Name)
                .IsRequired()
                .HasMaxLength(100)
                .UseCollation("NOCASE");

            entity.Property(project => project.Description)
                .HasMaxLength(300);

            entity.HasIndex(project => project.Name).IsUnique();

            entity.HasMany(project => project.Tasks)
                .WithOne(task => task.Project)
                .HasForeignKey(task => task.ProjectId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<TaskItem>(entity =>
        {
            entity.Property(task => task.Title)
                .IsRequired()
                .HasMaxLength(150);

            entity.Property(task => task.Description)
                .HasMaxLength(1000);

            entity.HasIndex(task => new { task.ProjectId, task.Status });
            entity.HasIndex(task => task.DueDate);

            entity.HasMany(task => task.Comments)
                .WithOne(comment => comment.Task)
                .HasForeignKey(comment => comment.TaskId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<Comment>(entity =>
        {
            entity.Property(comment => comment.Author)
                .IsRequired()
                .HasMaxLength(50);

            entity.Property(comment => comment.Body)
                .IsRequired()
                .HasMaxLength(500);
        });
    }

    public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        ApplyTimestamps();
        return base.SaveChangesAsync(cancellationToken);
    }

    public override int SaveChanges()
    {
        ApplyTimestamps();
        return base.SaveChanges();
    }

    private void ApplyTimestamps()
    {
        var utcNow = DateTime.UtcNow;
        var entries = ChangeTracker.Entries()
            .Where(entry => entry.Entity is ITimestampedEntity &&
                (entry.State == EntityState.Added || entry.State == EntityState.Modified));

        foreach (var entry in entries)
        {
            if (entry.Entity is ITimestampedEntity createdEntity && entry.State == EntityState.Added)
            {
                if (createdEntity.CreatedAt == default)
                {
                    createdEntity.CreatedAt = utcNow;
                }
            }

            if (entry.Entity is IUpdatableTimestampedEntity updatedEntity)
            {
                updatedEntity.UpdatedAt = utcNow;
            }
        }
    }
}
