namespace BTLWebEngLish.DTO;

public class ExerciseDto
{
    public int Id { get; set; }
    public string Title { get; set; }
    public string ExerciseType { get; set; }
    public string Topic { get; set; }
    public List<MaterialDto> Materials { get; set; }
    public List<QuestionDto> Questions { get; set; }
}