using System;
using Domain.DTOs.Courses;
using Infrasrtucture.APIResponces;
using Infrasrtucture.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controller;

[ApiController]
[Route("api/course")]
public class CourseController
{
    private readonly ICourseService courseService;


    public CourseController(ICourseService service)
    {
        courseService = service;
    }

    [HttpGet]
    public async Task<Responce<List<CourseGetDto>>> GetItemsAsync()
    {
        return await courseService.GetItemsAsync();
    }

    [HttpGet("{id:int}")]
    public async Task<Responce<CourseGetDto>> GetItemByIdAsync(int id)
    {
        return await courseService.GetItemByIdAsync(id);
    }
    [HttpPost]
    public async Task<Responce<string>> CreateItemAsync(CourseCreateDto dto)
    {
        return await courseService.CreateItemAsync(dto);
    }
    [HttpPut("{id:int}")]
    public async Task<Responce<string>> UpdateItemAsync(int id, CourseUpdateDto dto)
    {
        return await courseService.UpdateItemAsync(id, dto);
    }
    [HttpDelete]
    public async Task<Responce<string>> DeleteItemAsync(int id)
    {
        return await courseService.DeleteItemAsync(id);
    }

    [HttpGet("/students-per-course")]
    public async Task<Responce<List<GetStudentsPerCourseDto>>> GetStudentsPerCourse()
    {
        return await courseService.GetStudentsPerCourse();
    }
    [HttpGet("/most-popular-course")]
    
    public async Task<Responce<CourseGetDto>> GetMostPopularCourse()
    {
        return await courseService.GetMostPopularCourse();
    }
    [HttpGet("/least-popular-course")]
    public async Task<Responce<CourseGetDto>> GetLeastPopularCourses()
    {
        return await courseService.GetLeastPopularCourses();

    }
    [HttpGet("/top-three-course")]
    public async Task<Responce<List<CourseGetDto>>> GetTopThreeCourses()
    {
        return await courseService.GetTopThreeCourses();

    }

    

}
