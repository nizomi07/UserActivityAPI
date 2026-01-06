using Microsoft.AspNetCore.Mvc;
using UserActivityAPI.DTOs;
using UserActivityAPI.Entities;
using UserActivityAPI.Services;

namespace UserActivityAPI.Controllers;


[ApiController]
[Route("api/[controller]")]
public class ActivityTypeController(IActivityTypeService service) : ControllerBase
{
    [HttpPost]
    public async Task<ActionResult<ActivityType>> CreateAsync(CreateActivityTypeDto dto)
    {
        var createActivityType = await service.CreateAsync(dto);
        return Ok(createActivityType);
    }

    [HttpPut]
    public async Task<ActionResult<ActivityType>> UpdateAsync(UpdateActivityTypeDto dto)
    {
        var updateActivityType = await service.UpdateAsync(dto);
        return Ok(updateActivityType);
    }

    [HttpDelete]
    public async Task<ActionResult<ActivityType>> DeleteAsync(int id)
    {
        await service.DeleteAsync(id);
        return Ok();
    }

    [HttpGet]
    public async Task<ActionResult<List<ActivityType>>> ListAsync()
    {
        var activityTypes = await service.GetAllAsync();
        return Ok(activityTypes);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<ActivityType>> GetByIdAsync(int id)
    {
        var activityType = await service.GetByIdAsync(id);
        return Ok(activityType);
    }
}