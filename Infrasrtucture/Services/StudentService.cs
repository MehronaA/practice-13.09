using System;
using Dapper;
using Domain.DTOs.Students;
using Infrasrtucture.APIResponces;
using Infrasrtucture.Data;
using Infrasrtucture.Interfaces;

namespace Infrasrtucture.Services;

public class StudentService : IStudentService
{
    private readonly DataContext _context;
    public StudentService(DataContext context)
    {
        _context = context;
    }
    public async Task<Responce<string>> CreateItemAsync(StudentCreateDto dto)
    {
        await using var connection = _context.GetConnection();
        connection.Open();
        var cmd1 = "select * from students where fullname=@fullname,email=@email,phone=@phone";
        var res1 = await connection.QueryFirstOrDefaultAsync<StudentCreateDto>(cmd1, new { FullName = dto.FullName, Email = dto.Email, Phone = dto.Phone });
        if (res1 != null) return Responce<string>.Fail(404, "Student already exist");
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
        var cmd = "delete from students where studentId =@id";
        var result = await connection.ExecuteAsync(cmd, new { id });
        return result == 0
                ? Responce<string>.Fail(500, "Not deleted")
                : Responce<string>.Created("Deleted successfuly");
    }



    public async Task<Responce<StudentGetDto>> GetItemByIdAsync(int id)
    {
        await using var connection = _context.GetConnection();
        connection.Open();
        var cmd = "select * from students where studentId=@id";
        var result = await connection.QueryFirstAsync<StudentGetDto>(cmd, new { id });
        return result == null
                ? Responce<StudentGetDto>.Fail(404, "Not found")
                : Responce<StudentGetDto>.Ok(result, null);
    }

    public async Task<Responce<List<StudentGetDto>>> GetItemsAsync()
    {
        await using var connection = _context.GetConnection();
        connection.Open();
        var cmd = "select * from students";
        var result = await connection.QueryAsync<StudentGetDto>(cmd);
        return Responce<List<StudentGetDto>>.Ok(result.ToList());
    }

    

    public async Task<Responce<string>> UpdateItemAsync(int id, StudentUpdateDto dto)
    {
        await using var connection = _context.GetConnection();
        connection.Open();
        var cmd1 = "select * from groups where studentId=@StudentId";
        var res1 = await connection.QueryFirstOrDefaultAsync<StudentUpdateDto>(cmd1, new { StudentId = id });
        if (res1 == null) return Responce<string>.Fail(404, "Student does not exist");
        var cmd = "update students set fullname=@fullname,email=@email,phone=@phone,enrollmentDate=@enrollmentDate where studentId=@studentId";
        var result = await connection.ExecuteAsync(cmd, new { FullName = dto.FullName, Email = dto.Email, Phone = dto.Phone, EnrollmentDate = dto.EnrollmentDate });
        return result == 0
                ? Responce<string>.Fail(500, "Not updated")
                : Responce<string>.Created("Updated successfuly");
    }
    public async Task<Responce<List<GetStudentsWithGroupsDto>>> GetStudentsWithGroupsAsync()
    {
        await using var connection = _context.GetConnection();
        connection.Open();
        var cmd = @"select s.fullName,s.email,s.phone,g.groupName from students s
                    join  studentgroups sg ON s.studentId = sg.studentId
                    join groups g ON sg.groupId = g.groupId
                    order by s.fullName, g.groupName;";
        var result = await connection.QueryAsync<GetStudentsWithGroupsDto>(cmd);
        return Responce<List<GetStudentsWithGroupsDto>>.Ok(result.ToList(), null);
    }

    public async Task<Responce<List<StudentGetDto>>> GetStudentsWithoutGroupsAsync()
    {
        await using var connection = _context.GetConnection();
        connection.Open();
        var cmd = @"select * from students as s 
                left join studentgroups sg ON s.studentId = sg.studentId
                where sg.studentId IS NULL";
        var result = await connection.QueryAsync<StudentGetDto>(cmd);
        return Responce<List<StudentGetDto>>.Ok(result.ToList(), null);

    }

    public async  Task<Responce<List<StudentGetDto>>> GetDroppedOutStudentsAsync()
    {
        await using var connection = _context.GetConnection();
        connection.Open();
        var cmd = @"select * from students as s 
                left join studentgroups sg ON s.studentId = sg.studentId
                WHERE sg.status = 'Отчислен';";
        var result = await connection.QueryAsync<StudentGetDto>(cmd);
        return Responce<List<StudentGetDto>>.Ok(result.ToList(), null);   
    }

    public async  Task<Responce<List<StudentGetDto>>> GetGraduatedStudentsAsync()
    {
        await using var connection = _context.GetConnection();
        connection.Open();
        var cmd = @"select * from students as s 
                left join studentgroups sg ON s.studentId = sg.studentId
                WHERE sg.status = 'Завершил';";
        var result = await connection.QueryAsync<StudentGetDto>(cmd);
        return Responce<List<StudentGetDto>>.Ok(result.ToList(), null);  
    }
}
