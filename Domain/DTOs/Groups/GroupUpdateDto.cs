using System;

namespace Domain.DTOs.Groups;

public class GroupUpdateDto
{
    public int GroupId { get; set; }
    public string GroupName { get; set; }
    public int CourseId { get; set; }
    public int MentorId { get; set; }
    public DateOnly StartDate { get; set; }
    public DateOnly EndDate { get; set; }
}
