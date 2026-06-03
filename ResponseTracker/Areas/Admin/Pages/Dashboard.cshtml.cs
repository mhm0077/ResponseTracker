using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using ResponseTracker.Data;
using ResponseTracker.Domain.Entities;

namespace ResponseTracker.Areas.Admin.Pages;

public class DashboardModel(SurveyDbContext db) : PageModel
{
    public int TotalSurveys { get; set; }
    public int TotalInvitations { get; set; }
    public int TotalResponses { get; set; }
    public int CompletionRate { get; set; }
    public int UsedCount { get; set; }
    public int PendingCount { get; set; }
    public int ExpiredCount { get; set; }
    public int UnreadCount { get; set; }
    public List<RecentResponseItem> RecentResponses { get; set; } = new();
    public List<SurveyStatItem> SurveyStats { get; set; } = new();
    public List<Notification> Notifications { get; set; } = new();

    public async Task OnGetAsync()
    {
        TotalSurveys = await db.Surveys.CountAsync();
        TotalInvitations = await db.SurveyInvitations.CountAsync();
        TotalResponses = await db.Responses.CountAsync();

        UsedCount = await db.SurveyInvitations.CountAsync(x => x.IsUsed);
        ExpiredCount = await db.SurveyInvitations.CountAsync(x =>
            !x.IsUsed && x.ExpiresAt.HasValue && x.ExpiresAt < DateTime.UtcNow);
        PendingCount = TotalInvitations - UsedCount - ExpiredCount;

        CompletionRate = TotalInvitations > 0
            ? (int)Math.Round((double)UsedCount / TotalInvitations * 100)
            : 0;

        RecentResponses = await db.Responses
            .Include(r => r.Survey)
            .OrderByDescending(r => r.SubmittedAt)
            .Take(10)
            .Select(r => new RecentResponseItem
            {
                RespondentName = r.RespondentName,
                SurveyTitle = r.Survey.Title,
                SubmittedAt = r.SubmittedAt
            })
            .ToListAsync();

        SurveyStats = await db.Surveys
            .Select(s => new SurveyStatItem
            {
                Title = s.Title,
                ResponseCount = db.Responses.Count(r => r.SurveyId == s.Id)
            })
            .ToListAsync();

        Notifications = await db.Notifications
            .OrderByDescending(n => n.CreatedAt)
            .Take(20)
            .ToListAsync();

        UnreadCount = await db.Notifications.CountAsync(n => !n.IsRead);
    }

    public async Task<IActionResult> OnPostMarkAllReadAsync()
    {
        await db.Notifications
            .Where(n => !n.IsRead)
            .ExecuteUpdateAsync(s => s.SetProperty(n => n.IsRead, true));
        return RedirectToPage();
    }

    public class RecentResponseItem
    {
        public string? RespondentName { get; set; }
        public string SurveyTitle { get; set; } = string.Empty;
        public DateTime SubmittedAt { get; set; }
    }

    public class SurveyStatItem
    {
        public string Title { get; set; } = string.Empty;
        public int ResponseCount { get; set; }
    }
}
