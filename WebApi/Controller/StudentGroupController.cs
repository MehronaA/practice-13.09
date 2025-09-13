using System;
using Domain.DTOs.StudentGroups;
using Domain.DTOs.Students;
using Infrasrtucture.APIResponces;
using Infrasrtucture.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controller;
[ApiController]
[Route("api/studentgroup")]

public class StudentGroupController
{
    private readonly IStudentGroupService studentgroupService;
    public StudentGroupController(IStudentGroupService service)
    {
        studentgroupService = service;
    }
    [HttpGet]
    public async Task<Responce<List<StudentGroupGetDto>>> GetItemsAsync()
    {
        return await studentgroupService.GetItemsAsync();
    }
    [HttpGet("{id:int}")]
    public async Task<Responce<StudentGroupGetDto>> GetItemByIdAsync(int id)
    {
        return await studentgroupService.GetItemByIdAsync(id);
    }
    [HttpPost]

    public async Task<Responce<string>> CreateItemAsync(StudentGroupCreateDto dto)
    {
        return await studentgroupService.CreateItemAsync(dto);
    }
    [HttpPost("{id:int}")]
    public async Task<Responce<string>> UpdateItemAsync(int id, StudentGroupUpdateDto dto)
    {
        return await studentgroupService.UpdateItemAsync(id, dto);
    }
    [HttpPut("{id:int}")]
    public async Task<Responce<string>> DeleteItemAsync(int id)
    {
        return await studentgroupService.DeleteItemAsync(id);
    }
}
