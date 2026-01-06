namespace UserActivityAPI.DTOs;

public class UpdateUserActivityDto
{
    public int Id { get; set; }
    public string? UserId { get; set; }
    public int ActivityTypeId { get; set; }
    public string? Description { get; set; }
}