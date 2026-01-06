using Microsoft.EntityFrameworkCore;
using Quartz;
using UserActivityAPI.Data;

namespace UserActivityAPI.Jobs;

public class UserActivityAnalysisJob : IJob
{
    private readonly DataContext _context;
    private readonly ILogger<UserActivityAnalysisJob> _logger;

    public UserActivityAnalysisJob(DataContext context, ILogger<UserActivityAnalysisJob> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task Execute(IJobExecutionContext context)
    {
        _logger.LogInformation("Quartz Job started at {StartTime}", DateTime.UtcNow);

        try
        {
            var result = await _context.UserActivities
                .Include(u => u.ActivityType)
                .GroupBy(u => u.ActivityType.Name)
                .Select(g => new { ActivityType = g.Key, Count = g.Count() })
                .ToListAsync();

            foreach (var item in result)
            {
                _logger.LogInformation("ActivityType: {ActivityType}, Count: {Count}", item.ActivityType, item.Count);
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error occurred during Quartz Job execution");
        }

        _logger.LogInformation("Quartz Job finished at {EndTime}", DateTime.UtcNow);
    }
}