using System;

namespace Domain.DTOs.StudentGroups;

public class StudentGroupUpdateDto
{
    public int StudentGroupId { get; set; }
    public int StudentId { get; set; }
    public int GroupId { get; set; }
    public string Status { get; set; }
}
