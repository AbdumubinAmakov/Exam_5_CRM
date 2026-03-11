using Domain.Entities;
using Infrastructure.Interfaces;
using Infrastructure.Services;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers;

[ApiController]
[Route("api/time-tables")]
public class TimeTableController
{
    private readonly ITimeTableService _timeTableService = new TimeTableService();

    // GET: /api/time-tables/{groupId}
    [HttpGet("{groupId:int}")]
    public async Task<List<TimeTable>> GetGroupTimeTableAsync(int groupId)
    {
        return await _timeTableService.GetGroupTimeTableAsync(groupId);
    }

    // POST: /api/time-tables
    [HttpPost]
    public async Task<int> CreateTimeTableAsync(TimeTable entry)
    {
        return await _timeTableService.CreateTimeTableAsync(entry);
    }

    // PUT: /api/time-tables/{id}
    [HttpPut("{id:int}")]
    public async Task<int> UpdateTimeTableAsync(int id, TimeTable entry)
    {
        return await _timeTableService.UpdateTimeTableAsync(id, entry);
    }

    // DELETE: /api/time-tables/{id}
    [HttpDelete("{id:int}")]
    public async Task<int> DeleteTimeTableAsync(int id)
    {
        return await _timeTableService.DeleteTimeTableAsync(id);
    }
}