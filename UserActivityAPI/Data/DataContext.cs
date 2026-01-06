using Microsoft.EntityFrameworkCore;
using UserActivityAPI.Entities;

namespace UserActivityAPI.Data;

public class DataContext(DbContextOptions<DataContext> options) : DbContext(options)
{
    public DbSet<ActivityType> ActivityTypes { get; set; }
    public DbSet<UserActivity> UserActivities { get; set; }
}