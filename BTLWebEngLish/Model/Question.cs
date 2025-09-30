namespace BTLWebEngLish.Model;

public class Question
{
    public int Id { get; set; }
    public int ExerciseId { get; set; }
    public int? MaterialId { get; set; }
    public string QuestionText { get; set; } = null!;
    public string? QuestionType { get; set; }
    public string? CorrectAnswer { get; set; }
    public string? Explanation { get; set; }

    public Exercise Exercise { get; set; } = null!;
    public Material? Material { get; set; }
    public ICollection<Option> Options { get; set; } = new List<Option>();
    public ICollection<Answer> Answers { get; set; } = new List<Answer>();
}