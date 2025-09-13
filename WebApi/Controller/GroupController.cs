using System;
using System.Text.RegularExpressions;
using Domain.DTOs.Groups;
using Infrasrtucture.APIResponces;
using Infrasrtucture.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controller;

[ApiController]
[Route("api/group")]
public class GroupController
{
    private readonly IGroupService groupService;
    public GroupController(IGroupService service)
    {
        groupService = service;
    }
    [HttpGet]
    public async Task<Responce<List<GroupGetDto>>> GetItemsAsync()
    {
        return await groupService.GetItemsAsync();
    }
    [HttpGet("{id:int}")]
    public async Task<Responce<GroupGetDto>> GetItemByIdAsync(int id)
    {
        return await groupService.GetItemByIdAsync(id);
    }

    [HttpPost]
    public async Task<Responce<string>> CreateItemAsync(GroupCreateDto dto)
    {
        return await groupService.CreateItemAsync(dto);
    }
    [HttpPut]
    public async Task<Responce<string>> UpdateItemAsync(int id, GroupUpdateDto dto)
    {
        return await groupService.UpdateItemAsync(id, dto);
    }

    [HttpDelete("{id:int}")]
    public async Task<Responce<string>> DeleteItemAsync(int id)
    {
        return await groupService.DeleteItemAsync(id);
    }
    [HttpGet("get-students-per-group-count")]
    public async Task<Responce<List<GetStudentsPerGroupDto>>> GetStudentsPerGroupAsync()
    {
        return await groupService.GetStudentsPerGroupAsync();
    }
    [HttpGet("get-empty-groups")]
    public async Task<Responce<List<GroupGetDto>>> GetEmptyGroupsAsync()
    {
        return await groupService.GetEmptyGroupsAsync();
    }
}
