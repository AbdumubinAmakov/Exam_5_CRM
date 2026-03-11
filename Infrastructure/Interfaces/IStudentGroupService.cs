using System;
using Domain.DTO;
using Domain.Entities;

namespace Infrastructure.Interfaces;

public interface IStudentGroupService
{
    Task<int> AddStudentToGroupAsync(int groupId, int studentId);
    Task<int> RemoveStudentFromGroupAsync(int groupId, int studentId);

    Task<List<StudentInGroupDTO>> GetStudentsInGroupDetailsAsync(int groupId);
}
