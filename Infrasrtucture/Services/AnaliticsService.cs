using System;
using Dapper;
using Domain.DTOs.Atalitics;
using Infrasrtucture.APIResponces;
using Infrasrtucture.Data;
using Infrasrtucture.Interfaces;

namespace Infrasrtucture.Services;

public class AnaliticsService : IAnaliticsService
{
    private readonly DataContext _context;
    public AnaliticsService(DataContext context)
    {
        _context = context;
    }

    public async Task<Responce<GetComplectionRateDto>> GetCompletionRateAsync()
    {
        await using var connection = _context.GetConnection();
        connection.Open();
        var cmd = "select round(AVG((sg.status = 'Завершил')::int) * 100, 2) from studentgroups sg;";
        var result = await connection.QueryFirstOrDefaultAsync<GetComplectionRateDto>(cmd);
        return Responce<GetComplectionRateDto>.Ok(result, null);
    }
}
