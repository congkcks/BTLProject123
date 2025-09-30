using BTLWebEngLish.Data;
using BTLWebEngLish.DTO;
using BTLWebEngLish.Model;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Numerics;
namespace BTLWebEngLish.Controllers;

[Route("api/[controller]")]
[ApiController]
public class UsersController : ControllerBase
{
    private readonly EnglishContext _context;

    public UsersController(EnglishContext context)
    {
        _context = context;
    }

    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] UserRegisterDto user)
    {
        if (await _context.Users.AnyAsync(u => u.Email == user.Email))
        {
            return BadRequest("Email đã tồn tại");
        }

        // 1. Tạo user mới
        var newUser = new User
        {
            Username = user.Username,
            Email = user.Email,
            PasswordHash = user.Password, 
            CreatedAt = DateTime.Now
        };

        _context.Users.Add(newUser);
        await _context.SaveChangesAsync(); 

        // 2. Lấy toàn bộ Exercise
        var exercises = await _context.Exercises.ToListAsync();

        // 3. Tạo list LearningPlan
        var plans = exercises.Select(exercise => new LearningPlan
        {
            UserId = newUser.Id,
            ExerciseId = exercise.Id,
            PlanDate = DateTime.Now,
            Status = "Pending"
        }).ToList();

        // 4. Thêm hàng loạt và lưu 1 lần
        _context.LearningPlans.AddRange(plans);
        await _context.SaveChangesAsync();

        return Ok(new
        {
            message = "Đăng ký thành công",
            user = newUser.Username,
            totalPlans = plans.Count
        });
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] User login)
    {
        var user = await _context.Users
            .FirstOrDefaultAsync(u => u.Email == login.Email && u.PasswordHash == login.PasswordHash);

        if (user == null)
            return Unauthorized("Sai email hoặc mật khẩu");

        return Ok(new { message = "Đăng nhập thành công", user.Id, user.Username });
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetUser(int id)
    {
        var user = await _context.Users.FindAsync(id);
        if (user == null) return NotFound();

        return Ok(user);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateUser(int id, [FromBody] User updatedUser)
    {
        if (id != updatedUser.Id) return BadRequest();

        var user = await _context.Users.FindAsync(id);
        if (user == null) return NotFound();

        user.Username = updatedUser.Username;
        user.Email = updatedUser.Email;
        user.StreakDays = updatedUser.StreakDays;
        user.PasswordHash = updatedUser.PasswordHash;

        await _context.SaveChangesAsync();
        return Ok(new { message = "Cập nhật thành công" });
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteUser(int id)
    {
        var user = await _context.Users.FindAsync(id);
        if (user == null) return NotFound();

        _context.Users.Remove(user);
        await _context.SaveChangesAsync();

        return Ok(new { message = "Xóa thành công" });
    }

    [HttpGet("users/{userId}/exercises/pending")]
    public async Task<IActionResult> GetPendingExercises(int userId)
    {
        // Kiểm tra user tồn tại
        var userExists = await _context.Users.AnyAsync(u => u.Id == userId);
        if (!userExists)
        {
            return NotFound("User không tồn tại");
        }

        // Lấy danh sách bài tập chưa làm (Pending)
        var pendingExercises = await _context.LearningPlans
            .Where(lp => lp.UserId == userId && lp.Status == "Pending")
            .Include(lp => lp.Exercise) // load thông tin bài tập
            .Select(lp => new
            {
                lp.Exercise.Id,
                lp.Exercise.Title,
                lp.Exercise.Description,
                lp.Exercise.ExerciseType,
                lp.Exercise.Topic,
                lp.PlanDate,
                Status = lp.Status
            })
            .ToListAsync();

        return Ok(new
        {
            userId,
            count = pendingExercises.Count,
            exercises = pendingExercises
        });
    }

}
