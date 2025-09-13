using System;
using Domain.DTOs.Courses;
using Infrasrtucture.APIResponces;

namespace Infrasrtucture.Interfaces;

public interface ICourseService
{
    Task<Responce<List<CourseGetDto>>> GetItemsAsync();
    Task<Responce<CourseGetDto>> GetItemByIdAsync(int id);
    Task<Responce<string>> CreateItemAsync(CourseCreateDto dto);
    Task<Responce<string>> UpdateItemAsync(int id, CourseUpdateDto dto);
    Task<Responce<string>> DeleteItemAsync(int id);
    Task<Responce<List<GetStudentsPerCourseDto>>> GetStudentsPerCourse();
    Task<Responce<CourseGetDto>> GetMostPopularCourse();
    Task<Responce<CourseGetDto>> GetLeastPopularCourses();
    Task<Responce<List<CourseGetDto>>> GetTopThreeCourses();
}
