using System;

namespace Domain.DTOs.Mentors;

public class MentorCreateDto
{
    public string FullName { get; set; }
    public string Email { get; set; }
    public string Phone { get; set; }
    public string Specialization { get; set; }
}
