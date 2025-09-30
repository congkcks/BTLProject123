namespace BTLWebEngLish.DTO;

public class SubmissionDto
{
    public int UserId { get; set; }
    public int ExerciseId { get; set; }
    public List<AnswerDto> Answers { get; set; } = new();
}