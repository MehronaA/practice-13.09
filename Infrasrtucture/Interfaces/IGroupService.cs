using System;
using System.Text.RegularExpressions;
using Domain.DTOs.Groups;
using Infrasrtucture.APIResponces;

namespace Infrasrtucture.Interfaces;

public interface IGroupService
{
    Task<Responce<List<GroupGetDto>>> GetItemsAsync();
    Task<Responce<GroupGetDto>> GetItemByIdAsync(int id);

    Task<Responce<string>> CreateItemAsync(GroupCreateDto dto);
    Task<Responce<string>> UpdateItemAsync(int id, GroupUpdateDto dto);
    Task<Responce<string>> DeleteItemAsync(int id);
    Task<Responce<List<GetStudentsPerGroupDto>>> GetStudentsPerGroupAsync();
    Task<Responce<List<GroupGetDto>>> GetEmptyGroupsAsync();
}
