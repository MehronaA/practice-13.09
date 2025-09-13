using System;

namespace Domain.DTOs.Courses;

public class CourseGetDto
{
    public int CourseId { get; set; }
    public string Title { get; set; }
    public string Description { get; set; }
    public int DurationWeeks { get; set; }
}
