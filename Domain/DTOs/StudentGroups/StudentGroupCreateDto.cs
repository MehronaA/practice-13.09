using System;

namespace Domain.DTOs.StudentGroups;

public class StudentGroupCreateDto
{
    public int StudentId { get; set; }
    public int GroupId { get; set; }
    public string Status { get; set; }
}
