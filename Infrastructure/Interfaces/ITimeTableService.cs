using System;
using Domain.Entities;

namespace Infrastructure.Interfaces;

public interface ITimeTableService
{
    Task<List<TimeTable>> GetGroupTimeTableAsync(int groupId);
    Task<int> CreateTimeTableAsync(TimeTable timeTable);
    Task<int> UpdateTimeTableAsync(int id, TimeTable timeTable);
    Task<int> DeleteTimeTableAsync(int id);
}
