using System;

namespace Domain.DTOs.Mentors;

public class MentorUpdateDto
{
    public int MentorId { get; set; }
    public string FullName { get; set; }
    public string Email { get; set; }
    public string Phone { get; set; }
    public string Specialization { get; set; }
}
