namespace BTLWebEngLish.Model;


public class Badge
{
    public int Id { get; set; }
    public string BadgeName { get; set; } = null!;
    public string? Description { get; set; }
    public ICollection<UserBadge> UserBadges { get; set; } = new List<UserBadge>();
}