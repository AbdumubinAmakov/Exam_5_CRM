using System;
using System.Text.RegularExpressions;
using Domain.Entities;

namespace Infrastructure.Interfaces;

public interface IGroupService
{
    Task<List<Groupp>> GetGroupsAsync();
    Task<Groupp?> GetGroupByIdAsync(int id);
    Task<int> CreateGroupAsync(Groupp group);
    Task<int> UpdateGroupAsync(int id, Groupp group);
    Task<int> DeleteGroupAsync(int id);
}
