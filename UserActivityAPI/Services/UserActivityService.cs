using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using UserActivityAPI.Data;
using UserActivityAPI.DTOs;
using UserActivityAPI.Entities;
using UserActivityAPI.Responses;

namespace UserActivityAPI.Services;

public class UserActivityService(DataContext context, IMapper mapper, IMemoryCache memoryCache, ILogger<UserActivityService> logger) : IUserActivityService
{
    
    private const string UserActivitiesCacheKey = "UserActivities";
    private readonly ILogger<UserActivityService> _logger = logger;
    
    
    public async Task<Response<UserActivity>> CreateAsync(CreateUserActivityDto dto)
    {
        var startTime = DateTime.UtcNow;

        try
        {
            var userActivity = mapper.Map<UserActivity>(dto);

            context.UserActivities.Add(userActivity);
            await context.SaveChangesAsync();

            var executionTimeMs = (DateTime.UtcNow - startTime).TotalMilliseconds;

            _logger.LogInformation(
                "User activity created {@Activity}",
                new
                {
                    ActivityId = userActivity.Id,
                    ActivityTypeId = userActivity.ActivityTypeId,
                    userActivity.UserId,
                    userActivity.CreatedAt,
                    ExecutionTimeMs = executionTimeMs
                });

            return new Response<UserActivity>(userActivity);
        }
        catch (Exception ex)
        {
            _logger.LogError(
                ex,
                "Error while creating user activity for UserId {UserId}",
                dto.UserId);

            throw;
        }
    }


    public async Task<Response<UserActivity>> UpdateAsync(UpdateUserActivityDto dto)
    {
        var userActivity = mapper.Map<UserActivity>(dto);
        context.UserActivities.Update(userActivity);
        await context.SaveChangesAsync();
        return new Response<UserActivity>(userActivity);
    }

    public async Task<Response<List<UserActivity>>> GetAllAsync()
    {
        if (!memoryCache.TryGetValue(UserActivitiesCacheKey, out List<UserActivity>? userActivities))
        {
            userActivities = await context.UserActivities.ToListAsync();

            var cacheOptions = new MemoryCacheEntryOptions
            {
                SlidingExpiration = TimeSpan.FromSeconds(5)
            };
            
            memoryCache.Set(UserActivitiesCacheKey, userActivities, cacheOptions);
        }
        
        return new Response<List<UserActivity>>(userActivities!);
    }

    public async Task<Response<UserActivity>> GetByIdAsync(int id)
    {
        var userActivity = await context.UserActivities.FindAsync(id);
        
        return new Response<UserActivity>(userActivity!);
    }

    public async Task DeleteAsync(int id)
    {
        var userActivity = await context.UserActivities.FindAsync(id);
        context.UserActivities.Remove(userActivity!);
        await context.SaveChangesAsync();
    }
}