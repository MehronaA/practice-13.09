using System;
using Domain.DTOs.Mentors;
using Infrasrtucture.APIResponces;

namespace Infrasrtucture.Interfaces;

public interface IMentorService
{
    Task<Responce<List<MentorGetDto>>> GetItemsAsync();
    Task<Responce<MentorGetDto>> GetItemByIdAsync(int id);

    Task<Responce<string>> CreateItemAsync(MentorCreateDto dto);
    Task<Responce<string>> UpdateItemAsync(int id, MentorUpdateDto dto);
    Task<Responce<string>> DeleteItemAsync(int id);
    Task<Responce<MentorGetDto>> GetMentorWithMostStudentsAsync();
    Task<Responce<MentorGetDto>> GetMentorsWithMultipleCoursesAsync();
}
