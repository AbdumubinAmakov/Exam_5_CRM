using System;
using Domain.Entities;

namespace Infrastructure.Interfaces;

public interface IStudentService
{    
    Task<List<Student>> GetStudentsAsync();
    Task<Student?> GetStudentByIdAsync(int id);
    Task<int> CreateStudentAsync(Student student);
    Task<int> UpdateStudentAsync(int id, Student student);
    Task<int> DeleteStudentAsync(int id);
}
