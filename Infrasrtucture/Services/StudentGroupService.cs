using System;
using Dapper;
using Domain.DTOs.StudentGroups;
using Infrasrtucture.APIResponces;
using Infrasrtucture.Data;
using Infrasrtucture.Interfaces;

namespace Infrasrtucture.Services;

public class StudentGroupService : IStudentGroupService
{
    private readonly DataContext _context;
    public StudentGroupService(DataContext context)
    {
        _context = context;
    }
    public async Task<Responce<string>> CreateItemAsync(StudentGroupCreateDto dto)
    {
        await using var connection = _context.GetConnection();
        connection.Open();
        var cmd = "insert into studentgroups(studentId,groupId,status) values(@studentId,@groupId,@status)";
        var result = await connection.ExecuteAsync(cmd, dto);
        return result == 0
                ? Responce<string>.Fail(500, "Something goes wrong")
                : Responce<string>.Created("Created successfuly");
    }

    public async Task<Responce<string>> DeleteItemAsync(int id)
    {
        await using var connection = _context.GetConnection();
        connection.Open();
        var cmd = "delete from studentgroup where studentGroupId=@id";
        var result = await connection.ExecuteAsync(cmd, new { id });
        return result == 0
                ? Responce<string>.Fail(500, "Not deleted")
                : Responce<string>.Created("Deleted successfuly");
    }

    public async Task<Responce<StudentGroupGetDto>> GetItemByIdAsync(int id)
    {
        await using var connection = _context.GetConnection();
        connection.Open();
        var cmd = "select * from studentgroup where studentgroupId=@id";
        var result = await connection.QueryFirstAsync<StudentGroupGetDto>(cmd, new { id });
        return result == null
                ? Responce<StudentGroupGetDto>.Fail(404, "Not found")
                : Responce<StudentGroupGetDto>.Ok(result, null);
    }

    public async Task<Responce<List<StudentGroupGetDto>>> GetItemsAsync()
    {
        await using var connection = _context.GetConnection();
        connection.Open();
        var cmd = "select * from studentgroups";
        var result = await connection.QueryAsync<StudentGroupGetDto>(cmd);
        return Responce<List<StudentGroupGetDto>>.Ok(result.ToList());
    }

    public async Task<Responce<string>> UpdateItemAsync(int id ,StudentGroupUpdateDto dto)
    {
        await using var connection = _context.GetConnection();
        connection.Open();
        var cmd1 = "select * from mentors where studentgroupId=@studentgroupId";
        var res1 = await connection.QueryFirstOrDefaultAsync<StudentGroupUpdateDto>(cmd1, new {StudentgroupId=id });
        if (res1 == null) return Responce<string>.Fail(404, "StudentGroup does not exist");
        var cmd = "update studentgroups set studentId=@studentId, groupId=@groupId,status=@status where studentgroupId=@studentgroupId";
        var result = await connection.ExecuteAsync(cmd, new { StudentId = dto.StudentId, GroupId = dto.GroupId, Status = dto.Status});
        return result == 0
                ? Responce<string>.Fail(500, "Not updated")
                : Responce<string>.Created("Updated successfuly");
    }
}
