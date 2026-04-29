using Microsoft.EntityFrameworkCore;
using TaskBoard.Api.Models;

namespace TaskBoard.Api.Data;

public static class SeedData
{
    public static async Task InitializeAsync(AppDbContext dbContext)
    {
        if (await dbContext.Projects.AnyAsync())
        {
            return;
        }

        var utcNow = DateTime.UtcNow;

        var websiteRedesign = new Project
        {
            Name = "Website Redesign",
            Description = "Refresh the marketing site and landing pages before the next launch window.",
            CreatedAt = utcNow.AddDays(-21)
        };

        var mobileRelease = new Project
        {
            Name = "Mobile App Release",
            Description = "Coordinate release readiness for the Q2 mobile application update.",
            CreatedAt = utcNow.AddDays(-14)
        };

        var crmCleanup = new Project
        {
            Name = "Internal CRM Cleanup",
            Description = "Reduce stale records and improve the follow-up workflow used by operations.",
            CreatedAt = utcNow.AddDays(-10)
        };

        var tasks = new List<TaskItem>
        {
            new()
            {
                Project = websiteRedesign,
                Title = "Finalize homepage wireframes",
                Description = "Complete the responsive layouts for hero, feature grid, and contact CTA.",
                Priority = TaskPriority.High,
                Status = TaskProgressStatus.InProgress,
                DueDate = utcNow.AddDays(2),
                CreatedAt = utcNow.AddDays(-9),
                UpdatedAt = utcNow.AddDays(-1)
            },
            new()
            {
                Project = websiteRedesign,
                Title = "Audit broken checkout links",
                Description = "Verify all CTA destinations on high-traffic pages and patch failed routes.",
                Priority = TaskPriority.Critical,
                Status = TaskProgressStatus.Review,
                DueDate = utcNow.AddDays(-1),
                CreatedAt = utcNow.AddDays(-12),
                UpdatedAt = utcNow.AddHours(-18)
            },
            new()
            {
                Project = mobileRelease,
                Title = "Prepare release checklist",
                Description = "Create a final release runbook covering QA, app store assets, and approvals.",
                Priority = TaskPriority.Medium,
                Status = TaskProgressStatus.Todo,
                DueDate = utcNow.AddDays(5),
                CreatedAt = utcNow.AddDays(-7),
                UpdatedAt = utcNow.AddDays(-2)
            },
            new()
            {
                Project = mobileRelease,
                Title = "Verify push notification regressions",
                Description = "Run targeted regression tests for notification timing and deep links.",
                Priority = TaskPriority.High,
                Status = TaskProgressStatus.Done,
                DueDate = utcNow.AddDays(1),
                CreatedAt = utcNow.AddDays(-8),
                UpdatedAt = utcNow.AddDays(-1)
            },
            new()
            {
                Project = crmCleanup,
                Title = "Archive dormant accounts",
                Description = "Identify dormant accounts older than 18 months and archive them safely.",
                Priority = TaskPriority.Low,
                Status = TaskProgressStatus.Todo,
                DueDate = utcNow.AddDays(7),
                CreatedAt = utcNow.AddDays(-5),
                UpdatedAt = utcNow.AddDays(-1)
            },
            new()
            {
                Project = crmCleanup,
                Title = "Document lead-routing rules",
                Description = "Write down the current routing rules so handoffs are no longer tribal knowledge.",
                Priority = TaskPriority.Medium,
                Status = TaskProgressStatus.InProgress,
                DueDate = utcNow.AddDays(3),
                CreatedAt = utcNow.AddDays(-4),
                UpdatedAt = utcNow.AddHours(-10)
            }
        };

        var comments = new List<Comment>
        {
            new()
            {
                Task = tasks[0],
                Author = "Alicia",
                Body = "The mobile breakpoint still needs a tighter spacing pass before handoff.",
                CreatedAt = utcNow.AddDays(-2)
            },
            new()
            {
                Task = tasks[1],
                Author = "Rahul",
                Body = "Found two old promo URLs returning 404s. Fix is ready for review.",
                CreatedAt = utcNow.AddHours(-20)
            },
            new()
            {
                Task = tasks[3],
                Author = "Mina",
                Body = "Regression pass completed successfully on both iOS and Android.",
                CreatedAt = utcNow.AddDays(-1)
            },
            new()
            {
                Task = tasks[5],
                Author = "Chris",
                Body = "Please add one example for inbound partners and one for renewals.",
                CreatedAt = utcNow.AddHours(-6)
            }
        };

        await dbContext.Projects.AddRangeAsync(websiteRedesign, mobileRelease, crmCleanup);
        await dbContext.Tasks.AddRangeAsync(tasks);
        await dbContext.Comments.AddRangeAsync(comments);
        await dbContext.SaveChangesAsync();
    }
}
