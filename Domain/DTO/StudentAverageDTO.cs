using System;

namespace Domain.DTO;

public class StudentAverageDTO
{    
    public int StudentId { get; set; }
    public string FullName { get; set; } = string.Empty;
    public double AverageGrade { get; set; }
}
