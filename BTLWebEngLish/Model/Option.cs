namespace BTLWebEngLish.Model;
public class Option
{
    public int Id { get; set; }
    public int QuestionId { get; set; }
    public string OptionLabel { get; set; } = null!;
    public string OptionText { get; set; } = null!;
    public bool IsCorrect { get; set; }

    public Question Question { get; set; } = null!;
}