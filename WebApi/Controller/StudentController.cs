using System;
using System.Runtime.CompilerServices;
using Domain.DTOs.Students;
using Infrasrtucture.APIResponces;
using Infrasrtucture.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controller;
[ApiController]
[Route("api/student")]

public class StudentController
{
    private readonly IStudentService studentService;
    public StudentController(IStudentService service)
    {
        studentService = service;
    }

    [HttpGet]
    public async Task<Responce<List<StudentGetDto>>> GetItemsAsync()
    {
        return await studentService.GetItemsAsync();
    }
    [HttpGet("{id:int}")]
    public async Task<Responce<StudentGetDto>> GetItemByIdAsync(int id)
    {
        return await studentService.GetItemByIdAsync(id);

    }
    [HttpPost]

    public async Task<Responce<string>> CreateItemAsync(StudentCreateDto dto)
    {
        return await studentService.CreateItemAsync(dto);

    }
    [HttpPost("{id:int}")]
    public async Task<Responce<string>> UpdateItemAsync(int id, StudentUpdateDto dto)
    {
        return await studentService.UpdateItemAsync(id, dto);

    }
    [HttpPut("{id:int}")]
    public async Task<Responce<string>> DeleteItemAsync(int id)
    {
        return await studentService.DeleteItemAsync(id);

    }
    [HttpGet("get-students-with-groups")]

    public async Task<Responce<List<GetStudentsWithGroupsDto>>> GetStudentsWithGroupsAsync()
    {
        return await studentService.GetStudentsWithGroupsAsync();
    }
    [HttpGet("get-students-without-groups")]

    public async Task<Responce<List<StudentGetDto>>> GetStudentsWithoutGroupsAsync()
    {
        return await studentService.GetStudentsWithoutGroupsAsync();
    }
    [HttpGet("get-dropped-students")]

    public async Task<Responce<List<StudentGetDto>>> GetDroppedOutStudentsAsync()
    {
        return await studentService.GetDroppedOutStudentsAsync();
    }
    [HttpGet("get-graduated-students")]

    public async Task<Responce<List<StudentGetDto>>> GetGraduatedStudentsAsync()
    {
        return await studentService.GetGraduatedStudentsAsync();
    }
}
