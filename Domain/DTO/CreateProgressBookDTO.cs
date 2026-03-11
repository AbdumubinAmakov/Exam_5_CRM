using System;

namespace Domain.DTO;

public class CreateProgressBookDTO
{    
    public int StudentId { get; set; }
    public int GroupId { get; set; }
    public int Grade { get; set; }
    public bool IsAttended { get; set; }
    public string? Notes { get; set; }
    public int LateMinutes { get; set; }
    public string UpdateByUserId { get; set; } = string.Empty;
}
