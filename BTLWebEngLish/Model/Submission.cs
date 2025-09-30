namespace BTLWebEngLish.Model;
public class Submission
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public int ExerciseId { get; set; }
    public DateTime SubmittedAt { get; set; } = DateTime.UtcNow;
    public decimal? Score { get; set; }
    public bool IsCompleted { get; set; }
    public int? DurationMinutes { get; set; }

    public User User { get; set; } = null!;
    public Exercise Exercise { get; set; } = null!;
    public ICollection<Answer> Answers { get; set; } = new List<Answer>();
}
