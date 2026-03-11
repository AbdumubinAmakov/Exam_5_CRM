using Domain.Entities;
using Infrastructure.Interfaces;
using Infrastructure.Services;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers;

[ApiController]
[Route("api/groups")]
public class GroupsController
{
    private readonly IGroupService _groupService = new GroupService();

    // GET: /api/groups
    [HttpGet]
    public async Task<List<Groupp>> GetAllAsync()
    {
        return await _groupService.GetGroupsAsync();
    }

    // GET: /api/groups/{id}
    [HttpGet("{id:int}")]
    public async Task<Groupp?> GetByIdAsync(int id)
    {
        return await _groupService.GetGroupByIdAsync(id);
    }

    // POST: /api/groups
    [HttpPost]
    public async Task<int> CreateAsync(Groupp group)
    {
        return await _groupService.CreateGroupAsync(group);
    }

    // PUT: /api/groups/{id}
    [HttpPut("{id:int}")]
    public async Task<int> UpdateAsync(int id, Groupp group)
    {
        return await _groupService.UpdateGroupAsync(id, group);
    }

    // DELETE: /api/groups/{id}
    [HttpDelete("{id:int}")]
    public async Task<int> DeleteAsync(int id)
    {
        return await _groupService.DeleteGroupAsync(id);
    }
}