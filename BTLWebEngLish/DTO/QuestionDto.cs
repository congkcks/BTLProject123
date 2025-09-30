namespace BTLWebEngLish.DTO;

public class QuestionDto
{
    public int Id { get; set; }
    public string QuestionText { get; set; }
    public string QuestionType { get; set; }
    public string CorrectAnswer { get; set; }
    public List<OptionDto> Options { get; set; }
}