using System;
using Domain.DTO;
using Domain.Entities;

namespace Infrastructure.Interfaces;

public interface IProgressBookService
{
    // Task<int> CreateProgressAsync(ProgressBook dto);
    Task<int> CreateProgressAsync(CreateProgressBookDTO dto);
    Task<int> UpdateProgressAsync(int id, ProgressBook progress);
    Task<List<ProgressBook>> GetStudentProgressAsync(int studentId);
    Task<List<ProgressBook>> GetGroupProgressAsync(int groupId);
    Task<StudentAverageDTO> GetStudentAverageGradeAsync(int studentId);

}
