using Domain.Entities;
using Infrastructure.Interfaces;
using Infrastructure.Services;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers;

[ApiController]
[Route("api/students")]
public class StudentController
{
    private readonly IStudentService _studentService = new StudentService();
    
    // GET: /api/students
    [HttpGet]
    public async Task<List<Student>> GetAllAsync()
    {
        return await _studentService.GetStudentsAsync();
    }

    // GET: /api/students/{id}
    [HttpGet("{id:int}")]
    public async Task<Student?> GetByIdAsync(int id)
    {
        return await _studentService.GetStudentByIdAsync(id);
    }

    // POST: /api/students
    [HttpPost]
    public async Task<int> AddAsync(Student student)
    {
        return await _studentService.CreateStudentAsync(student);
    }

    // PUT: /api/students/{id}
    [HttpPut("{id:int}")]
    public async Task<int> UpdateAsync(int id, Student student)
    {
        return await _studentService.UpdateStudentAsync(id, student);
    }
    
    // DELETE: /api/students/{id}
    [HttpDelete("{id:int}")]
    public async Task<int> DeleteAsync(int id)
    {
        return await _studentService.DeleteStudentAsync(id);
    }
}