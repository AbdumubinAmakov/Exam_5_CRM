using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Dapper;
using Domain.Entities;
using Infrastructure.Context;
using Infrastructure.Interfaces;

namespace Infrastructure.Services;

public class GroupService : IGroupService
{
    private readonly DateContext _context = new();

    public async Task<List<Groupp>> GetGroupsAsync()
    {
        using var connection = _context.GetDbConnection();
        var sql = "SELECT * FROM Groups ORDER BY Id";
        var groups = await connection.QueryAsync<Groupp>(sql);
        return groups.ToList();
    }

    public async Task<Groupp?> GetGroupByIdAsync(int id)
    {
        using var connection = _context.GetDbConnection();
        var sql = "SELECT * FROM Groups WHERE Id = @Id";
        var group = await connection.QueryFirstOrDefaultAsync<Groupp>(sql, new { Id = id });
        return group;
    }

    public async Task<int> CreateGroupAsync(Groupp group)
    {
        if (group.StartDate >= group.EndDate)
            throw new ArgumentException("StartDate must be less than EndDate", nameof(group.StartDate));

        using var connection = _context.GetDbConnection();
        var sql = @"
            INSERT INTO Groups (Name, StartDate, EndDate, CreatedDate)
            VALUES (@Name, @StartDate, @EndDate, @CreatedDate)
            RETURNING Id";

        group.CreatedDate = DateTime.UtcNow;
        var id = await connection.ExecuteScalarAsync<int>(sql, group);

        return id;
    }

    public async Task<int> UpdateGroupAsync(int id, Groupp group)
    {
        if (group.StartDate >= group.EndDate)
            throw new ArgumentException("StartDate must be less than EndDate", nameof(group.StartDate));

        using var connection = _context.GetDbConnection();

        var sqlCheck = "SELECT 1 FROM Groups WHERE Id = @Id";
        var exists = await connection.QuerySingleOrDefaultAsync<int?>(sqlCheck, new { Id = id });
        if (exists != 1)
            return 0;

        var sqlUpdate = @"
            UPDATE Groups
            SET Name = @Name,
                StartDate = @StartDate,
                EndDate = @EndDate
            WHERE Id = @Id";

        var result = await connection.ExecuteAsync(sqlUpdate, group);

        return result;
    }

    public async Task<int> DeleteGroupAsync(int id)
    {
        using var connection = _context.GetDbConnection();

        var sqlCheck = "SELECT 1 FROM Groups WHERE Id = @Id";
        var exists = await connection.QuerySingleOrDefaultAsync<int?>(sqlCheck, new { Id = id });
        if (exists != 1)
            return 0;

        var sqlDelete = "DELETE FROM Groups WHERE Id = @Id";
        var result = await connection.ExecuteAsync(sqlDelete, new { Id = id });
        return result;
    }
}