namespace UserActivityAPI.Entities;

public class UserActivity : BaseEntity
{
    public string UserId { get; set; } = null!;
    public int ActivityTypeId { get; set; }
    public string? Description { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public ActivityType ActivityType { get; set; } = null!;
}