using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using BTLWebEngLish.Data;

namespace BTLWebEngLish.Controllers;

[ApiController]
[Route("api/[controller]")]
public class DashboardController : ControllerBase
{
    private readonly EnglishContext _context;

    public DashboardController(EnglishContext context)
    {
        _context = context;
    }

    [HttpGet("summary/{userId}")]
    public async Task<IActionResult> GetSummary(int userId)
    {
        var user = await _context.Users.FindAsync(userId);
        if (user == null) return NotFound();

        var completedLessons = await _context.Submissions
            .Where(s => s.UserId == userId && s.IsCompleted)
            .CountAsync();

        var totalLessons = await _context.Exercises.CountAsync();

        var totalMinutes = await _context.Submissions
            .Where(s => s.UserId == userId)
            .SumAsync(s => (int?)s.DurationMinutes ?? 0);

        return Ok(new
        {
            streakDays = user.StreakDays,
            predictedScore = 685,
            completedLessons,
            totalLessons,
            studyTimeHours = totalMinutes / 60
        });
    }

    [HttpGet("progress/{userId}")]
    public async Task<IActionResult> GetProgress(int userId)
    {
        var totalByType = await _context.Exercises
            .GroupBy(e => e.ExerciseType)
            .Select(g => new { Type = g.Key, Count = g.Count() })
            .ToListAsync();

        var completedByType = await _context.Submissions
            .Where(s => s.UserId == userId && s.IsCompleted)
            .Include(s => s.Exercise)
            .GroupBy(s => s.Exercise.ExerciseType)
            .Select(g => new { Type = g.Key, Count = g.Count() })
            .ToListAsync();

        var progress = totalByType.Select(t => new
        {
            skill = t.Type,
            completed = completedByType.FirstOrDefault(c => c.Type == t.Type)?.Count ?? 0,
            total = t.Count
        }).ToList();

        return Ok(new
        {
            overallCompletion = (int)(progress.Sum(p => p.completed) * 100.0 / progress.Sum(p => p.total)),
            bySkill = progress.ToDictionary(
                p => p.skill ?? "Unknown",
                p => (int)(p.completed * 100.0 / (p.total == 0 ? 1 : p.total))
            )
        });
    }

    [HttpGet("today/{userId}")]
    public async Task<IActionResult> GetTodayPlan(int userId)
    {
        var today = DateTime.Today;
        var plans = await _context.LearningPlans
            .Include(lp => lp.Exercise)
            .Where(lp => lp.UserId == userId && lp.PlanDate == today)
            .ToListAsync();

        return Ok(new
        {
            date = today,
            plans = plans.Select(p => new
            {
                p.ExerciseId,
                title = p.Exercise.Title,
                p.Status,
                expectedDuration = 45
            })
        });
    }

    [HttpGet("recent-results/{userId}")]
    public async Task<IActionResult> GetRecentResults(int userId)
    {
        var results = await _context.Submissions
            .Include(s => s.Exercise)
            .Where(s => s.UserId == userId)
            .OrderByDescending(s => s.SubmittedAt)
            .Take(5)
            .ToListAsync();

        return Ok(results.Select(r => new
        {
            r.ExerciseId,
            title = r.Exercise.Title,
            r.Score,
            r.SubmittedAt
        }));
    }

    [HttpGet("badges/{userId}")]
    public async Task<IActionResult> GetBadges(int userId)
    {
        var badges = await _context.UserBadges
            .Include(ub => ub.Badge)
            .Where(ub => ub.UserId == userId)
            .ToListAsync();

        return Ok(badges.Select(b => new
        {
            badgeName = b.Badge.BadgeName,
            b.Badge.Description,
            b.AwardedAt
        }));
    }

    [HttpGet("goals/{userId}")]
    public IActionResult GetGoals(int userId)
    {
        return Ok(new
        {
            targetScore = 700,
            currentScore = 685,
            targetHours = 12,
            completedHours = 10
        });
    }
}
