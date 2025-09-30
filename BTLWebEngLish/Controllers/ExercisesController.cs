using BTLWebEngLish.Data;
using BTLWebEngLish.DTO;
using BTLWebEngLish.Model;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BTLWebEngLish.Controllers;

[Route("api/[controller]")]
[ApiController]
public class ExercisesController : ControllerBase
{
    private readonly EnglishContext _context;

    public ExercisesController(EnglishContext context)
    {
        _context = context;
    }

    [HttpGet("by-topic")]
    public async Task<ActionResult> GetExercisesByTopic()
    {
        var grouped = await _context.Exercises
            .Include(e => e.Materials)
            .Include(e => e.Questions)
                .ThenInclude(q => q.Options)
            .GroupBy(e => e.Topic)
            .Select(g => new
            {
                Topic = g.Key,
                Exercises = g.Select(e => new ExerciseDto
                {
                    Id = e.Id,
                    Title = e.Title,
                    ExerciseType = e.ExerciseType,
                    Topic = e.Topic,
                    Materials = e.Materials.Select(m => new MaterialDto
                    {
                        Id = m.Id,
                        MaterialType = m.MaterialType,
                        Content = m.Content
                    }).ToList(),
                    Questions = e.Questions.Select(q => new QuestionDto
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



    [HttpGet("{id}")]
    public async Task<ActionResult<ExerciseDto>> GetExercise(int id)
    {
        var exercise = await _context.Exercises
            .Include(e => e.Materials)
            .Include(e => e.Questions)
                .ThenInclude(q => q.Options)
            .Where(e => e.Id == id)
            .Select(e => new ExerciseDto
            {
                Id = e.Id,
                Title = e.Title,
                ExerciseType = e.ExerciseType,
                Topic = e.Topic,
                Materials = e.Materials.Select(m => new MaterialDto
                {
                    Id = m.Id,
                    MaterialType = m.MaterialType,
                    Content = m.Content
                }).ToList(),
                Questions = e.Questions.Select(q => new QuestionDto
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
            })
            .FirstOrDefaultAsync();

        if (exercise == null)
        {
            return NotFound();
        }

        return Ok(exercise);
    }


    [HttpPost]
    public async Task<IActionResult> CreateExercise([FromBody] Exercise exercise)
    {
        _context.Exercises.Add(exercise);
        await _context.SaveChangesAsync();
        return Ok(exercise);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateExercise(int id, [FromBody] Exercise updated)
    {
        if (id != updated.Id) return BadRequest();

        _context.Entry(updated).State = EntityState.Modified;
        await _context.SaveChangesAsync();
        return Ok(updated);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteExercise(int id)
    {
        var ex = await _context.Exercises.FindAsync(id);
        if (ex == null) return NotFound();

        _context.Exercises.Remove(ex);
        await _context.SaveChangesAsync();
        return Ok(new { message = "Deleted" });
    }
}
