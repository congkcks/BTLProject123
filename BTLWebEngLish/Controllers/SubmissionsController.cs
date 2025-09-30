using BTLWebEngLish.Data;
using BTLWebEngLish.DTO;
using BTLWebEngLish.Model;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

[ApiController]
[Route("api/[controller]")]
public class SubmissionsController : ControllerBase
{
    private readonly EnglishContext _context;

    public SubmissionsController(EnglishContext context)
    {
        _context = context;
    }

    // POST /api/submissions
    [HttpPost]
    public async Task<IActionResult> Submit([FromBody] SubmissionDto dto)
    {
        var submission = new Submission
        {
            UserId = dto.UserId,
            ExerciseId = dto.ExerciseId,
            SubmittedAt = DateTime.Now,
            IsCompleted = true,
            DurationMinutes = 10 // có thể tính từ FE gửi lên
        };

        _context.Submissions.Add(submission);
        await _context.SaveChangesAsync();

        foreach (var ans in dto.Answers)
        {
            var answer = new Answer
            {
                SubmissionId = submission.Id,
                QuestionId = ans.QuestionId,
                OptionId = ans.OptionId,
                AnswerText = ans.AnswerText,
                IsCorrect = await CheckAnswer(ans)
            };
            _context.Answers.Add(answer);
        }

        // Tính điểm
        var totalQuestions = dto.Answers.Count;
        var correct = dto.Answers.Count(a => a.OptionId != null &&
                                             _context.Options.Any(o => o.Id == a.OptionId && o.IsCorrect));
        submission.Score = Math.Round((decimal)correct / totalQuestions * 100, 2);

        await _context.SaveChangesAsync();

        return Ok(new { message = "Nộp bài thành công", submission.Score });
    }

    // GET /api/submissions/user/{userId}
    [HttpGet("user/{userId}")]
    public async Task<IActionResult> GetByUser(int userId)
    {
        var subs = await _context.Submissions
            .Where(s => s.UserId == userId)
            .Include(s => s.Exercise)
            .ToListAsync();

        return Ok(subs);
    }

    // GET /api/submissions/{id}
    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var sub = await _context.Submissions
            .Include(s => s.Answers)
            .ThenInclude(a => a.Question)
            .FirstOrDefaultAsync(s => s.Id == id);

        if (sub == null) return NotFound();

        return Ok(sub);
    }

    private async Task<bool> CheckAnswer(AnswerDto ans)
    {
        if (ans.OptionId != null)
        {
            var option = await _context.Options.FindAsync(ans.OptionId);
            return option?.IsCorrect ?? false;
        }

        return false; 
    }
}
