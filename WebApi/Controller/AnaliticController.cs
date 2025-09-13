using System;
using Domain.DTOs.Atalitics;
using Infrasrtucture.APIResponces;
using Infrasrtucture.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controller;

[ApiController]
[Route("api/analitic")]
public class AnaliticController
{
    private readonly IAnaliticsService analiticService;
    public AnaliticController(IAnaliticsService service)
    {
        analiticService = service;
    }

    [HttpGet("get-complection-rate")]
    public async Task<Responce<GetComplectionRateDto>> GetCompletionRateAsync()
    {
        return await analiticService.GetCompletionRateAsync();
    }
}
