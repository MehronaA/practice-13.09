using System;
using Domain.DTOs.Atalitics;
using Infrasrtucture.APIResponces;

namespace Infrasrtucture.Interfaces;

public interface IAnaliticsService
{
    Task<Responce<GetComplectionRateDto>> GetCompletionRateAsync();
}
