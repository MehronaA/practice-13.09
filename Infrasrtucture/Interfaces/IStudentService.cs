using System;
using Domain.DTOs.Students;
using Infrasrtucture.APIResponces;

namespace Infrasrtucture.Interfaces;

public interface IStudentService
{
    Task<Responce<List<StudentGetDto>>> GetItemsAsync();
    Task<Responce<StudentGetDto>> GetItemByIdAsync(int id);

    Task<Responce<string>> CreateItemAsync(StudentCreateDto dto);
    Task<Responce<string>> UpdateItemAsync(int id, StudentUpdateDto dto);
    Task<Responce<string>> DeleteItemAsync(int id);
    Task<Responce<List<GetStudentsWithGroupsDto>>> GetStudentsWithGroupsAsync();
    Task<Responce<List<StudentGetDto>>> GetStudentsWithoutGroupsAsync();
    Task<Responce<List<StudentGetDto>>> GetDroppedOutStudentsAsync();
    Task<Responce<List<StudentGetDto>>> GetGraduatedStudentsAsync();
}
