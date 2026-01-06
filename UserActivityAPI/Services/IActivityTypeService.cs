using UserActivityAPI.DTOs;
using UserActivityAPI.Entities;
using UserActivityAPI.Responses;

namespace UserActivityAPI.Services;

public interface IActivityTypeService
{
    Task<Response<ActivityType>> CreateAsync(CreateActivityTypeDto dto);
    Task<Response<ActivityType>> UpdateAsync(UpdateActivityTypeDto dto);
    Task<Response<List<ActivityType>>> GetAllAsync();
    Task<Response<ActivityType>> GetByIdAsync(int id);
    Task DeleteAsync(int id);
}