namespace UserActivityAPI.Entities;

public class ActivityType : BaseEntity
{
    public string Name { get; set; } = null!;

    public ICollection<UserActivity> UserActivities { get; set; }
        = new List<UserActivity>();
}
