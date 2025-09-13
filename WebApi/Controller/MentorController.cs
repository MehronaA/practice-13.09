using System;
using Domain.DTOs.Mentors;
using Domain.Entities;
using Infrasrtucture.APIResponces;
using Infrasrtucture.Interfaces;
using Infrasrtucture.Services;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controller;

[ApiController]
[Route("api/mentor")]
public class MentorController
{
    private readonly IMentorService mentorService;
    public MentorController(IMentorService service)
    {
        mentorService = service;
    }
    [HttpGet]
    public async Task<Responce<List<MentorGetDto>>> GetItemsAsync()
    {
        return await mentorService.GetItemsAsync();
    }
    [HttpGet("{id:int}")]
    public async Task<Responce<MentorGetDto>> GetItemByIdAsync(int id)
    {
        return await mentorService.GetItemByIdAsync(id);
    }
    [HttpPost]
    public async Task<Responce<string>> CreateItemAsync(MentorCreateDto dto)
    {
        return await mentorService.CreateItemAsync(dto);
    }
    [HttpPut("{id:int}")]
    public async Task<Responce<string>> UpdateItemAsync(int id, MentorUpdateDto dto)
    {
        return await mentorService.UpdateItemAsync(id, dto);
    }
    [HttpDelete("{id:int}")]
    public async Task<Responce<string>> DeleteItemAsync(int id)
    {
        return await mentorService.DeleteItemAsync(id);
    }
    [HttpGet("get-mentors-with-most-students")]
    public async Task<Responce<MentorGetDto>> GetMentorWithMostStudentsAsync()
    {
        return await mentorService.GetMentorWithMostStudentsAsync();
    }
    [HttpGet("get-mentors-with-multiple-courses")]
    public async Task<Responce<MentorGetDto>> GetMentorsWithMultipleCoursesAsync()
    {
        return await mentorService.GetMentorsWithMultipleCoursesAsync();
    }
}
