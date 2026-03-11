using Domain.DTO;
using Infrastructure.Interfaces;
using Infrastructure.Services;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers;

[ApiController]
[Route("api/student-groups")]
public class StudentGroupController
{
    private readonly IStudentGroupService _studentGroupService = new StudentGroupService();

    // GET: /api/student-groups/{groupId}/students
    [HttpGet("{groupId:int}/students")]
    public async Task<List<StudentInGroupDTO>> GetStudentsInGroupAsync(int groupId)
    {
        return await _studentGroupService.GetStudentsInGroupDetailsAsync(groupId);
    }

    // POST: /api/student-groups/{groupId}/students/{studentId}
    [HttpPost("{groupId:int}/students/{studentId:int}")]
    public async Task<int> AddStudentToGroupAsync(int groupId, int studentId)
    {
        return await _studentGroupService.AddStudentToGroupAsync(groupId, studentId);
    }

    // DELETE: /api/student-groups/{groupId}/students/{studentId}
    [HttpDelete("{groupId:int}/students/{studentId:int}")]
    public async Task<int> RemoveStudentFromGroupAsync(int groupId, int studentId)
    {
        return await _studentGroupService.RemoveStudentFromGroupAsync(groupId, studentId);
    }
}