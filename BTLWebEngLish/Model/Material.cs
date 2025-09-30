namespace BTLWebEngLish.Model;

public class Material
{
    public int Id { get; set; }
    public int ExerciseId { get; set; }
    public string MaterialType { get; set; } = null!;
    public string Content { get; set; } = null!;
    public Exercise Exercise { get; set; } = null!;
}