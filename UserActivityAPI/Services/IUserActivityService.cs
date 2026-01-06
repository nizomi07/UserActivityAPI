using UserActivityAPI.DTOs;
using UserActivityAPI.Entities;
using UserActivityAPI.Responses;

namespace UserActivityAPI.Services;

public interface IUserActivityService
{
    Task<Response<UserActivity>> CreateAsync(CreateUserActivityDto dto);
    Task<Response<UserActivity>> UpdateAsync(UpdateUserActivityDto dto);
    Task<Response<List<UserActivity>>> GetAllAsync();
    Task<Response<UserActivity>> GetByIdAsync(int id);
    Task DeleteAsync(int id);
}