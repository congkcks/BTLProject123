using BTLWebEngLish.Data;
using BTLWebEngLish.Model;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BTLWebEngLish.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AnswersController : ControllerBase
    {
        private readonly EnglishContext _context;
        public AnswersController(EnglishContext context) => _context = context;

        [HttpPost]
        public async Task<IActionResult> Post(Answer a)
        {
            _context.Answers.Add(a);
            await _context.SaveChangesAsync();
            return Ok(a);
        }

        [HttpGet("submission/{submissionId}")]
        public async Task<IActionResult> GetBySubmission(int submissionId) =>
            Ok(await _context.Answers.Where(x => x.SubmissionId == submissionId).ToListAsync());
    }
}
