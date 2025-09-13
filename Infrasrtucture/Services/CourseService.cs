using System;
using Dapper;
using Domain.DTOs.Courses;
using Infrasrtucture.APIResponces;
using Infrasrtucture.Data;
using Infrasrtucture.Interfaces;

namespace Infrasrtucture.Services;

public class CourseService : ICourseService
{
    private readonly DataContext _context;
    public CourseService(DataContext context)
    {
        _context = context;
    }

    public async Task<Responce<string>> CreateItemAsync(CourseCreateDto dto)
    {
        await using var connection = _context.GetConnection();
        connection.Open();
        var cmd1 = "select * from courses where title=@title";
        var res1 = await connection.QueryFirstOrDefaultAsync<CourseCreateDto>(cmd1, new { Title = dto.Title });
        if (res1 != null) return Responce<string>.Fail(404, "Course already exist");
        var cmd = "insert into courses(title,description,durationWeeks) values(@title,@description,@durationWeeks)";
        var result = await connection.ExecuteAsync(cmd, dto);
        return result == 0
                ? Responce<string>.Fail(500, "Something goes wrong")
                : Responce<string>.Created("Created successfuly");
    }

    public async Task<Responce<string>> DeleteItemAsync(int id)
    {
        await using var connection = _context.GetConnection();
        connection.Open();
        var cmd = "delete from courses where courseId =@id";
        var result = await connection.ExecuteAsync(cmd, new { id });
        return result == 0
                ? Responce<string>.Fail(500, "Not deleted")
                : Responce<string>.Created("Deleted successfuly");
    }

    public async Task<Responce<CourseGetDto>> GetItemByIdAsync(int id)
    {
        await using var connection = _context.GetConnection();
        connection.Open();
        var cmd = "select * from courses where courseId=@id";
        var result = await connection.QueryFirstAsync<CourseGetDto>(cmd, new { id });
        return result == null
                ? Responce<CourseGetDto>.Fail(404, "Not found")
                : Responce<CourseGetDto>.Ok(result, null);
    }

    public async Task<Responce<List<CourseGetDto>>> GetItemsAsync()
    {
        await using var connection = _context.GetConnection();
        connection.Open();
        var cmd = "select * from courses";
        var result = await connection.QueryAsync<CourseGetDto>(cmd);
        return Responce<List<CourseGetDto>>.Ok(result.ToList());
    }

    public async Task<Responce<string>> UpdateItemAsync(int id, CourseUpdateDto dto)
    {
        await using var connection = _context.GetConnection();
        connection.Open();

        var cmd1 = "select * from courses where courseId=@CourseId";
        var res1 = await connection.QueryFirstOrDefaultAsync<CourseGetDto>(cmd1, new { CourseId = id });
        if (res1 == null) return Responce<string>.Fail(404, "User does not exist");
        var cmd = "update courses set title=@title,description=@description,durationWeeks=@durationWeeks where courseId=@courseId";
        var result = await connection.ExecuteAsync(cmd, new { Title = dto.Title, Description = dto.Description, DurationWeeks = dto.DurationWeeks });
        return result == 0
                ? Responce<string>.Fail(500, "Not updated")
                : Responce<string>.Created("Updated successfuly");
    }
    public async Task<Responce<List<GetStudentsPerCourseDto>>> GetStudentsPerCourse()
    {
        await using var connection = _context.GetConnection();
        connection.Open();
        var cmd = @"select  c.title, COUNT(sg.studentId) FROM courses as  c
                    left join groups g ON c.courseId = g.courseId
                    left join studentgroups sg ON g.groupId = sg.groupId";
        var result = await connection.QueryAsync<GetStudentsPerCourseDto>(cmd);
        return Responce<List<GetStudentsPerCourseDto>>.Ok(result.ToList(), null);

    }
    public async Task<Responce<CourseGetDto>> GetMostPopularCourse()
    {
        await using var connection = _context.GetConnection();
        connection.Open();
        var cmd = @"select c.title,COUNT(sg.studentId) from courses c
                left join groups g ON c.courseId = g.courseId
                left join studentgroups sg ON g.groupId = sg.groupId
                group by c.title
                order by count(sg.studentId) desc limit 1 ";
        var result = await connection.QueryFirstOrDefaultAsync<CourseGetDto>(cmd);
        return Responce<CourseGetDto>.Ok(result, null);
    }
    public async Task<Responce<CourseGetDto>> GetLeastPopularCourses()
    {
        await using var connection = _context.GetConnection();
        connection.Open();
        var cmd = @"select c.title,count(sg.studentId) from courses c
                left join groups g ON c.courseId = g.courseId
                left join studentgroups sg ON g.groupId = sg.groupId
                group by c.title
                order by count(sg.studentId) limit  1 ";
        var result = await connection.QueryFirstOrDefaultAsync<CourseGetDto>(cmd);
        return Responce<CourseGetDto>.Ok(result, null);
    }
    public async Task<Responce<List<CourseGetDto>>> GetTopThreeCourses()
    {
        await using var connection = _context.GetConnection();
        connection.Open();
        var cmd = @"select c.title,COUNT(sg.studentId) from courses c
                left join groups g ON c.courseId = g.courseId
                left join studentgroups sg ON g.groupId = sg.groupId
                group by c.title
                order by count(sg.studentId) desc limit 3 ";
        var result = await connection.QueryAsync<CourseGetDto>(cmd);
        return Responce<List<CourseGetDto>>.Ok(result.ToList(), null);
    }
    
}
