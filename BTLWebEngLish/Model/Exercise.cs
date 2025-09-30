namespace BTLWebEngLish.Model;
public class Exercise
{
    public int Id { get; set; }
    public string Title { get; set; } = null!;
    public string? Description { get; set; }
    public string? ExerciseType { get; set; }
    public string? Topic { get; set; }
    public bool IsAssignedToday { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public ICollection<Material> Materials { get; set; } = new List<Material>();
    public ICollection<Question> Questions { get; set; } = new List<Question>();
    public ICollection<Submission> Submissions { get; set; } = new List<Submission>();
    public ICollection<LearningPlan> LearningPlans { get; set; } = new List<LearningPlan>();
}