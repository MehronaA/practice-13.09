using System;

namespace Domain.DTOs.Courses;

public class CourseCreateDto
{
    public string Title { get; set; }
    public string Description { get; set; }
    public int DurationWeeks { get; set; }
}
