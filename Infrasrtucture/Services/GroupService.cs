using System;
using System.Text.RegularExpressions;
using Dapper;
using Domain.DTOs.Groups;
using Infrasrtucture.APIResponces;
using Infrasrtucture.Data;
using Infrasrtucture.Interfaces;

namespace Infrasrtucture.Services;

public class GroupService : IGroupService
{

    private readonly DataContext _context;
    public GroupService(DataContext context)
    {
        _context = context;
    }

    public async Task<Responce<string>> CreateItemAsync(GroupCreateDto dto)
    {
        await using var connection = _context.GetConnection();
        connection.Open();
        var cmd = "insert into groups(groupName,courseId,mentorId,startDate,endDate) values(@groupName,@courseId,@mentorId,@startDate,@endDate)";
        var result = await connection.ExecuteAsync(cmd, dto);
        return result == 0
                ? Responce<string>.Fail(500, "Something goes wrong")
                : Responce<string>.Created("Created successfuly");
    }

    public async Task<Responce<string>> DeleteItemAsync(int id)
    {
        await using var connection = _context.GetConnection();
        connection.Open();
        var cmd = "delete from courses where groupId =@id";
        var result = await connection.ExecuteAsync(cmd, new { id });
        return result == 0
                ? Responce<string>.Fail(500, "Not deleted")
                : Responce<string>.Created("Deleted successfuly");
    }



    public async Task<Responce<GroupGetDto>> GetItemByIdAsync(int id)
    {
        await using var connection = _context.GetConnection();
        connection.Open();
        var cmd = "select * from groups where groupId=@id";
        var result = await connection.QueryFirstAsync<GroupGetDto>(cmd, new { id });
        return result == null
                ? Responce<GroupGetDto>.Fail(404, "Not found")
                : Responce<GroupGetDto>.Ok(result, null);
    }

    public async Task<Responce<List<GroupGetDto>>> GetItemsAsync()
    {
        await using var connection = _context.GetConnection();
        connection.Open();
        var cmd = "select * from groups";
        var result = await connection.QueryAsync<GroupGetDto>(cmd);
        return Responce<List<GroupGetDto>>.Ok(result.ToList());
    }



    public async Task<Responce<string>> UpdateItemAsync(int id, GroupUpdateDto dto)
    {
        await using var connection = _context.GetConnection();
        connection.Open();
        var cmd1 = "select * from groups where groupId=@GroupId";
        var res1 = await connection.QueryFirstOrDefaultAsync<GroupUpdateDto>(cmd1, new { GroupId = id });
        if (res1 == null) return Responce<string>.Fail(404, "User does not exist");
        var cmd = "update groups set groupName=@groupName,courseId=@courseId,mentorId=@mentorId,startDate=@startDate,endDate=@endDate where groupId=@groupId";
        var result = await connection.ExecuteAsync(cmd, new { GroupName = dto.GroupName, CourseId = dto.CourseId, MentorId = dto.MentorId, StartDate = dto.StartDate, EndDate = dto.EndDate, GroupId = dto.GroupId });
        return result == 0
                ? Responce<string>.Fail(500, "Not updated")
                : Responce<string>.Created("Updated successfuly");
    }

    public async Task<Responce<List<GetStudentsPerGroupDto>>> GetStudentsPerGroupAsync()
    {
        await using var connection = _context.GetConnection();
        connection.Open();
        var cmd = @"select g.groupName, COUNT(sg.studentId) from groups g
                    left join studentgroups sg ON g.groupId = sg.groupId";
        var result = await connection.QueryAsync<GetStudentsPerGroupDto>(cmd);
        return Responce<List<GetStudentsPerGroupDto>>.Ok(result.ToList(), null);  
    }
    public async Task<Responce<List<GroupGetDto>>> GetEmptyGroupsAsync()
    {
        await using var connection = _context.GetConnection();
        connection.Open();
        var cmd = "select * from groups as g left join studentgroups sg ON g.groupId = sg.groupId where sg.studentId is null";
        var result = await connection.QueryAsync<GroupGetDto>(cmd);
        return Responce<List<GroupGetDto>>.Ok(result.ToList(), null);  
    }

}
