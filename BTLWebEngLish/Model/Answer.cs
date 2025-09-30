namespace BTLWebEngLish.Model;

public class Answer
{
    public int Id { get; set; }
    public int SubmissionId { get; set; }
    public int QuestionId { get; set; }
    public int? OptionId { get; set; }
    public string? AnswerText { get; set; }
    public bool IsCorrect { get; set; }

    public Submission Submission { get; set; } = null!;
    public Question Question { get; set; } = null!;
    public Option? Option { get; set; }
}