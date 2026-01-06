using AutoMapper;
using UserActivityAPI.DTOs;
using UserActivityAPI.Entities;

namespace UserActivityAPI.AutoMapper;

public class MapperProfile : Profile
{
    public MapperProfile()
    {
        CreateMap<CreateActivityTypeDto, ActivityType>();
        CreateMap<UpdateActivityTypeDto, ActivityType>();
        
        CreateMap<CreateUserActivityDto, UserActivity>();
        CreateMap<UpdateUserActivityDto, UserActivity>();
    }
}