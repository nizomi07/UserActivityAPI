using Microsoft.AspNetCore.Mvc;
using UserActivityAPI.DTOs;
using UserActivityAPI.Entities;
using UserActivityAPI.Services;

namespace UserActivityAPI.Controllers;


[ApiController]
[Route("api/[controller]")]
public class UserActivityController(IUserActivityService service) : ControllerBase
{
    [HttpPost]
    public async Task<ActionResult<UserActivity>> CreateAsync(CreateUserActivityDto dto)
    {
        var createUserActivity = await service.CreateAsync(dto);
        return Ok(createUserActivity);
    }

    [HttpPut]
    public async Task<ActionResult<UserActivity>> UpdateAsync(UpdateUserActivityDto dto)
    {
        var updateUserActivity = await service.UpdateAsync(dto);
        return Ok(updateUserActivity);
    }

    [HttpDelete]
    public async Task<ActionResult<UserActivity>> DeleteAsync(int id)
    {
        await service.DeleteAsync(id);
        return Ok();
    }

    [HttpGet]
    public async Task<ActionResult<List<UserActivity>>> ListAsync()
    {
        var userActivities = await service.GetAllAsync();
        return Ok(userActivities);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<UserActivity>> GetByIdAsync(int id)
    {
        var activityType = await service.GetByIdAsync(id);
        return Ok(activityType);
    }
}