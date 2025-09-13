using System;
using Domain.DTOs.Statistics;
using Infrasrtucture.APIResponces;
using Infrasrtucture.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controller;
[ApiController]
[Route("api/statistic")]

public class StatisticController
{
    private readonly IStatisticService statisticService;
    public StatisticController(IStatisticService service)
    {
        statisticService = service;
    }
    [HttpGet("get-total-students-count")]
    public async Task<Responce<GetTotalCountDto>> GetTotalStudentsCountAsync()
    {
        return await statisticService.GetTotalStudentsCountAsync();
    }
    [HttpGet("get-total-groups-count")]

    public async Task<Responce<GetTotalCountDto>> GetTotalGroupsCountAsync()
    {
        return await statisticService.GetTotalGroupsCountAsync();
    }
    [HttpGet("get-total-course-count")]
    
    public async Task<Responce<GetTotalCountDto>> GetTotalCoursesCountAsync()
    {
        return await statisticService.GetTotalCoursesCountAsync();

    }
    [HttpGet("get-total-mentors-count")]

    public async Task<Responce<GetTotalCountDto>> GetTotalMentorsCountAsync()
    {
        return await statisticService.GetTotalMentorsCountAsync();

    }
    [HttpGet("get-all-start-dates-count")]
    
    public async Task<Responce<GetStartDatesDto>> GetAllStartDatesAsync()
    {
        return await statisticService.GetAllStartDatesAsync();

    }

}
