using System;

namespace Domain.DTOs.Students;

public class StudentCreateDto
{
    public string FullName { get; set; }
    public string Email { get; set; }
    public string Phone { get; set; }
    public DateOnly EnrollmentDate { get; set; }
}
