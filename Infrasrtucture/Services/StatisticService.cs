using System;
using Dapper;
using Domain.DTOs.Statistics;
using Infrasrtucture.APIResponces;
using Infrasrtucture.Data;
using Infrasrtucture.Interfaces;

namespace Infrasrtucture.Services;

public class StatisticService : IStatisticService
{
    private readonly DataContext _context;
    public StatisticService(DataContext context)
    {
        _context = context;
    }
    public async Task<Responce<GetStartDatesDto>> GetAllStartDatesAsync()
    {
        await using var connection = _context.GetConnection();
        connection.Open();
        var cmd = "select count(startDate) from group";
        var result = await connection.ExecuteScalarAsync<GetStartDatesDto>(cmd);
        return Responce<GetStartDatesDto>.Ok(result, null);
    }

    public async Task<Responce<GetTotalCountDto>> GetTotalCoursesCountAsync()
    {
        await using var connection = _context.GetConnection();
        connection.Open();
        var cmd = "select count(*) from courses";
        var result = await connection.ExecuteScalarAsync<GetTotalCountDto>(cmd);
        return Responce<GetTotalCountDto>.Ok(result, null);
    }

    public async Task<Responce<GetTotalCountDto>> GetTotalGroupsCountAsync()
    {
        await using var connection = _context.GetConnection();
        connection.Open();
        var cmd = "select count(*) from groups";
        var result = await connection.ExecuteScalarAsync<GetTotalCountDto>(cmd);
        return Responce<GetTotalCountDto>.Ok(result, null);
    }

    public async  Task<Responce<GetTotalCountDto>> GetTotalMentorsCountAsync()
    {
        await using var connection = _context.GetConnection();
        connection.Open();
        var cmd = "select count(*) from mentors";
        var result = await connection.ExecuteScalarAsync<GetTotalCountDto>(cmd);
        return Responce<GetTotalCountDto>.Ok(result, null);
    }

    public async  Task<Responce<GetTotalCountDto>> GetTotalStudentsCountAsync()
    {
        await using var connection = _context.GetConnection();
        connection.Open();
        var cmd = "select count(*) from students";
        var result = await connection.ExecuteScalarAsync<GetTotalCountDto>(cmd);
        return Responce<GetTotalCountDto>.Ok(result, null);
    }
}
