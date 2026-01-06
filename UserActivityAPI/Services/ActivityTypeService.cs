using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using UserActivityAPI.Data;
using UserActivityAPI.DTOs;
using UserActivityAPI.Entities;
using UserActivityAPI.Responses;

namespace UserActivityAPI.Services;

public class ActivityTypeService(DataContext context, IMapper mapper, IMemoryCache memoryCache) : IActivityTypeService
{
    private const string ActivityTypesCacheKey = "ActivityTypes";
    
    public async Task<Response<ActivityType>> CreateAsync(CreateActivityTypeDto dto)
    {
        var activityType = mapper.Map<ActivityType>(dto);
        context.ActivityTypes.Add(activityType);
        await context.SaveChangesAsync();
        return new Response<ActivityType>(activityType);
    }

    public async Task<Response<ActivityType>> UpdateAsync(UpdateActivityTypeDto dto)
    {
        var activityType = mapper.Map<ActivityType>(dto);
        context.ActivityTypes.Update(activityType);
        await context.SaveChangesAsync();
        return new Response<ActivityType>(activityType);
    }

    public async Task<Response<List<ActivityType>>> GetAllAsync()
    {
        if (!memoryCache.TryGetValue(ActivityTypesCacheKey, out List<ActivityType>? activityTypes))
        {
            activityTypes = await context.ActivityTypes.ToListAsync();

            var cacheOptions = new MemoryCacheEntryOptions
            {
                SlidingExpiration = TimeSpan.FromSeconds(5)
            };
            
            memoryCache.Set(ActivityTypesCacheKey, activityTypes, cacheOptions);
        }
        
        return new Response<List<ActivityType>>(activityTypes!);
    }

    public async Task<Response<ActivityType>> GetByIdAsync(int id)
    {
        var activityType = await context.ActivityTypes.FindAsync(id);
        
        return new Response<ActivityType>(activityType!);
    }

    public async Task DeleteAsync(int id)
    {
        var activityType = await context.ActivityTypes.FindAsync(id);
        context.ActivityTypes.Remove(activityType!);
        await context.SaveChangesAsync();
    }
}