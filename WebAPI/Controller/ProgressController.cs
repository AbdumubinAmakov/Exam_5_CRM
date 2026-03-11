using Domain.DTO;
using Domain.Entities;
using Infrastructure.Interfaces;
using Infrastructure.Services;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers
{
    [ApiController]
    [Route("api/progress")]
    public class ProgressController
    {
        private readonly IProgressBookService _progressService;

        public ProgressController(IProgressBookService progressService)
        {
            _progressService = progressService;
        }

        [HttpGet("student/{studentId:int}")]
        public async Task<List<ProgressBook>> GetStudentProgressAsync(int studentId)
        {
            return await _progressService.GetStudentProgressAsync(studentId);
        }

        [HttpGet("group/{groupId:int}")]
        public async Task<List<ProgressBook>> GetGroupProgressAsync(int groupId)
        {
            return await _progressService.GetGroupProgressAsync(groupId);
        }

        [HttpGet("average/{studentId:int}")]
        public async Task<StudentAverageDTO> GetStudentAverageAsync(int studentId)
        {
            return await _progressService.GetStudentAverageGradeAsync(studentId);
        }

        [HttpPost]
        public async Task<int> CreateProgressAsync(CreateProgressBookDTO dto)
        {
            return await _progressService.CreateProgressAsync(dto);
        }

        [HttpPut("{id:int}")]
        public async Task<int> UpdateProgressAsync(int id, ProgressBook progress)
        {
            return await _progressService.UpdateProgressAsync(id, progress);
        }
    }
}