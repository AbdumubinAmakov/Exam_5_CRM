using System;

namespace Domain.DTO;

public class StudentInGroupDTO
{
        public int StudentId { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
}
