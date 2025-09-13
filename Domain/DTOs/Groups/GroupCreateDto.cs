using System;

namespace Domain.DTOs.Groups;

public class GroupCreateDto
{
    public string GroupName { get; set; }
    public int CourseId { get; set; }
    public int MentorId { get; set; }
    public DateOnly StartDate { get; set; }
    public DateOnly EndDate { get; set; }
}
