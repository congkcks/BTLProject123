using BTLWebEngLish.Data;
using BTLWebEngLish.DTO;
using BTLWebEngLish.Model;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BTLWebEngLish.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class LearningPlansController : ControllerBase
    {
        private readonly EnglishContext _context;

        public LearningPlansController(EnglishContext context)
        {
            _context = context;
        }

        // GET: api/learningplans/user/1
        [HttpGet("user/{userId}")]
        public async Task<IActionResult> GetLearningPlansByUser(int userId)
        {
            var plans = await _context.LearningPlans
                .Include(lp => lp.Exercise)
                .Include(lp => lp.User)
                .Where(lp => lp.UserId == userId)
                .Select(lp => new
                {
                    lp.PlanId,
                    lp.UserId,
                    lp.ExerciseId,
                    ExerciseTitle = lp.Exercise.Title,
                    lp.PlanDate,
                    lp.Status,
                    lp.StartTime,
                    lp.EndTime,
                    // lấy điểm từ Submissions
                    Score = _context.Submissions
                        .Where(s => s.UserId == lp.UserId && s.ExerciseId == lp.ExerciseId)
                        .OrderByDescending(s => s.SubmittedAt)
                        .Select(s => s.Score)
                        .FirstOrDefault(),
                    IsCompleted = _context.Submissions
                        .Any(s => s.UserId == lp.UserId && s.ExerciseId == lp.ExerciseId && s.IsCompleted)
                })
                .ToListAsync();

            return Ok(plans);
        }

        // POST: api/learningplans
        [HttpPost]
        public async Task<IActionResult> CreateLearningPlan([FromBody] LearningPlan learningPlan)
        {
            _context.LearningPlans.Add(learningPlan);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(GetLearningPlansByUser), new { userId = learningPlan.UserId }, learningPlan);
        }

        // PUT: api/learningplans/{id}
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateLearningPlan(int id, [FromBody] LearningPlan learningPlan)
        {
            var existing = await _context.LearningPlans.FindAsync(id);
            if (existing == null)
                return NotFound();

            existing.Status = learningPlan.Status;
            existing.StartTime = learningPlan.StartTime;
            existing.EndTime = learningPlan.EndTime;

            await _context.SaveChangesAsync();
            return Ok(existing);
        }

        
        [HttpGet("user/{userId}/learning-plan")]
        public async Task<ActionResult> GetLearningPlanByTopic(int userId)
        {
            var grouped = await _context.LearningPlans
                .Where(lp => lp.UserId == userId)
                .Include(lp => lp.Exercise)
                    .ThenInclude(e => e.Materials)
                .Include(lp => lp.Exercise)
                    .ThenInclude(e => e.Questions)
                        .ThenInclude(q => q.Options)
                .GroupBy(lp => lp.Exercise.Topic)
                .Select(g => new
                {
                    Topic = g.Key,
                    Exercises = g.Select(lp => new
                    {
                        ExerciseId = lp.Exercise.Id,
                        lp.Exercise.Title,
                        lp.Exercise.ExerciseType,
                        lp.Status,                // Pending / InProgress / Done
                        lp.PlanDate,
                        lp.StartTime,
                        lp.EndTime,
                        Materials = lp.Exercise.Materials.Select(m => new MaterialDto
                        {
                            Id = m.Id,
                            MaterialType = m.MaterialType,
                            Content = m.Content
                        }).ToList(),
                        Questions = lp.Exercise.Questions.Select(q => new QuestionDto
                        {
                            Id = q.Id,
                            QuestionText = q.QuestionText,
                            QuestionType = q.QuestionType,
                            CorrectAnswer = q.CorrectAnswer,
                            Options = q.Options.Select(o => new OptionDto
                            {
                                Id = o.Id,
                                OptionLabel = o.OptionLabel,
                                OptionText = o.OptionText,
                                IsCorrect = o.IsCorrect
                            }).ToList()
                        }).ToList()
                    }).ToList()
                })
                .ToListAsync();

            return Ok(grouped);
        }

    }
}
