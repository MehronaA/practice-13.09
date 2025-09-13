using System;

namespace Domain.DTOs.Students;

public class GetStudentsWithGroupsDto
{
    public string FullName { get; set; }
    public string Email { get; set; }
    public string Phone { get; set; }
    public string GroupName { get; set; }
}
