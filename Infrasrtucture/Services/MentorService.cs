using System;
using Dapper;
using Domain.DTOs.Mentors;
using Infrasrtucture.APIResponces;
using Infrasrtucture.Data;
using Infrasrtucture.Interfaces;

namespace Infrasrtucture.Services;

public class MentorService : IMentorService
{
    private readonly DataContext _context;
    public MentorService(DataContext context)
    {
        _context = context;
    }

    public async Task<Responce<string>> CreateItemAsync(MentorCreateDto dto)
    {
        await using var connection = _context.GetConnection();
        connection.Open();
        var cmd1 = "select * from mentors where fullName=@fullName,email=@email,Phone=@phone,specialization=@specialization";
        var res1 = await connection.QueryFirstOrDefaultAsync<MentorCreateDto>(cmd1, new { FullName = dto.FullName, Email = dto.Email, Phone = dto.Phone, Specialization = dto.Specialization });
        if (res1 != null) return Responce<string>.Fail(404, "Course already exist");
        var cmd = "insert into mentors(fullName,email,Phone,specialization) values(@fullName,@email,@phone,@specialization)";
        var result = await connection.ExecuteAsync(cmd, dto);
        return result == 0
                ? Responce<string>.Fail(500, "Something goes wrong")
                : Responce<string>.Created("Created successfuly");
    }

    public async Task<Responce<string>> DeleteItemAsync(int id)
    {
        await using var connection = _context.GetConnection();
        connection.Open();
        var cmd = "delete from mentors where mentorId =@id";
        var result = await connection.ExecuteAsync(cmd, new { id });
        return result == 0
                ? Responce<string>.Fail(500, "Not deleted")
                : Responce<string>.Created("Deleted successfuly");
    }

    public async Task<Responce<MentorGetDto>> GetItemByIdAsync(int id)
    {
        await using var connection = _context.GetConnection();
        connection.Open();
        var cmd = "select * from mentors where mentorId=@id";
        var result = await connection.QueryFirstAsync<MentorGetDto>(cmd, new { id });
        return result == null
                ? Responce<MentorGetDto>.Fail(404, "Not found")
                : Responce<MentorGetDto>.Ok(result, null);
    }

    public async Task<Responce<List<MentorGetDto>>> GetItemsAsync()
    {
        await using var connection = _context.GetConnection();
        connection.Open();
        var cmd = "select * from mentors";
        var result = await connection.QueryAsync<MentorGetDto>(cmd);
        return Responce<List<MentorGetDto>>.Ok(result.ToList());
    }

    public async Task<Responce<string>> UpdateItemAsync(int id, MentorUpdateDto dto)
    {
        await using var connection = _context.GetConnection();
        connection.Open();
        var cmd1 = "select * from mentors where mentorId=@MentorId";
        var res1 = await connection.QueryFirstOrDefaultAsync<MentorUpdateDto>(cmd1, new { MEntorId = id });
        if (res1 == null) return Responce<string>.Fail(404, "Mentor does not exist");
        var cmd = "update mentors set fullName=@fullName,email=@email,Phone=@phone,specialization=@specialization where mentorId=@mentorId";
        var result = await connection.ExecuteAsync(cmd, new { FullName = dto.FullName, Email = dto.Email, Phone = dto.Phone, Specialization = dto.Specialization });
        return result == 0
                ? Responce<string>.Fail(500, "Not updated")
                : Responce<string>.Created("Updated successfuly");
    }

    public async Task<Responce<MentorGetDto>> GetMentorWithMostStudentsAsync()
    {
        await using var connection = _context.GetConnection();
        connection.Open();
        var cmd = @"select *,count(sg.studentId) from mentors m
                    join groups g ON m.mentorId = g.mentorId
                    join studentgroups sg ON g.groupId = sg.groupId
                    group by m.mentorId, m.fullName, m.email
                    order by count(sg.studentId) desc limit 1";
        var result = await connection.QueryFirstOrDefaultAsync<MentorGetDto>(cmd);
        return Responce<MentorGetDto>.Ok(result, null);
    }
    public async  Task<Responce<MentorGetDto>> GetMentorsWithMultipleCoursesAsync()
    {
        await using var connection = _context.GetConnection();
        connection.Open();
        var cmd = @"select * from mentors m
                    join groups g ON g.mentorId = m.mentorId
                    group BY m.mentorId, m.fullName
                    having count(distinct g.courseId) > 1";
        var result = await connection.QueryFirstOrDefaultAsync<MentorGetDto>(cmd);
        return Responce<MentorGetDto>.Ok(result, null);
    }
}
