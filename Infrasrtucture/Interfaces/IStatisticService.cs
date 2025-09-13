using System;
using Domain.DTOs.Statistics;
using Infrasrtucture.APIResponces;

namespace Infrasrtucture.Interfaces;

public interface IStatisticService
{
    Task<Responce<GetTotalCountDto>> GetTotalStudentsCountAsync();
    Task<Responce<GetTotalCountDto>> GetTotalGroupsCountAsync();
    Task<Responce<GetTotalCountDto>> GetTotalCoursesCountAsync();
    Task<Responce<GetTotalCountDto>> GetTotalMentorsCountAsync();
    Task<Responce<GetStartDatesDto>> GetAllStartDatesAsync();
}
