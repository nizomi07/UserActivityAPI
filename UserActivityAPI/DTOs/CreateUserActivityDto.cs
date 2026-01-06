using UserActivityAPI.Entities;

namespace UserActivityAPI.DTOs;

public class CreateUserActivityDto
{
    public string? UserId { get; set; }
    public int ActivityTypeId { get; set; }
    public string? Description { get; set; }
}