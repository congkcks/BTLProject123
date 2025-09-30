namespace BTLWebEngLish.Model;
using System.ComponentModel.DataAnnotations;
public class LearningPlan
{
    [Key]
    public int PlanId { get; set; }
    public int UserId { get; set; }
    public int ExerciseId { get; set; }
    public DateTime? PlanDate { get; set; }
    public string? Status { get; set; }
    public DateTime? StartTime { get; set; }
    public DateTime? EndTime { get; set; }

    public User User { get; set; } = null!;
    public Exercise Exercise { get; set; } = null!;

}
