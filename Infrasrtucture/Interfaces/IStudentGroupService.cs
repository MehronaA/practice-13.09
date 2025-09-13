using System;
using Domain.DTOs.StudentGroups;
using Infrasrtucture.APIResponces;

namespace Infrasrtucture.Interfaces;

public interface IStudentGroupService
{
    Task<Responce<List<StudentGroupGetDto>>> GetItemsAsync();
    Task<Responce<StudentGroupGetDto>> GetItemByIdAsync(int id );

    Task<Responce<string>> CreateItemAsync(StudentGroupCreateDto dto);
    Task<Responce<string>> UpdateItemAsync(int id,StudentGroupUpdateDto dto);
    Task<Responce<string>> DeleteItemAsync(int id);
}
