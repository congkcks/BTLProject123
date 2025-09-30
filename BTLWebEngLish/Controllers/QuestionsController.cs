using BTLWebEngLish.Data;
using BTLWebEngLish.Model;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BTLWebEngLish.Controllers;

[Route("api/[controller]")]
[ApiController]
public class QuestionsController : ControllerBase
{
    private readonly EnglishContext _context;
    public QuestionsController(EnglishContext context) => _context = context;

    [HttpGet("exercise/{exerciseId}")]
    public async Task<IActionResult> GetByExercise(int exerciseId) =>
        Ok(await _context.Questions.Where(q => q.ExerciseId == exerciseId).ToListAsync());

    [HttpPost]
    public async Task<IActionResult> Post(Question q)
    {
        _context.Questions.Add(q);
        await _context.SaveChangesAsync();
        return Ok(q);
    }
}
