using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Dapper;
using Domain.Entities;
using Infrastructure.Context;
using Infrastructure.Interfaces;

namespace Infrastructure.Services
{
    public class TimeTableService : ITimeTableService
    {
        private readonly DateContext _context = new();

        public async Task<List<TimeTable>> GetGroupTimeTableAsync(int groupId)
        {
            using var connection = _context.GetDbConnection();
            var sql = "SELECT * FROM TimeTable WHERE GroupId = @GroupId ORDER BY DayOfWeek, FromTime";
            var list = await connection.QueryAsync<TimeTable>(sql, new { GroupId = groupId });
            return list.ToList();
        }

        public async Task<int> CreateTimeTableAsync(TimeTable entry)
        {
            if (entry.fromTime >= entry.toTime)
                throw new ArgumentException("FromTime must be less than ToTime");

            using var connection = _context.GetDbConnection();

            var exists = await connection.QuerySingleOrDefaultAsync<int?>(
                "SELECT 1 FROM TimeTable WHERE GroupId = @GroupId AND DayOfWeek = @DayOfWeek",
                new { entry.groupid, entry.dayOfWeek });
            if (exists == 1)
                throw new ArgumentException("A timetable entry already exists for this group on this day");

            var sql = @"
                INSERT INTO TimeTable (DayOfWeek, FromTime, ToTime, CreatedDate, UpdatedDate, GroupId)
                VALUES (@DayOfWeek, @FromTime, @ToTime, @CreatedDate, @UpdatedDate, @GroupId)
                RETURNING Id";

            entry.createdDate = DateTime.UtcNow;
            entry.updatedDate = DateTime.UtcNow;

            var id = await connection.ExecuteScalarAsync<int>(sql, entry);
            return id;
        }

        public async Task<int> UpdateTimeTableAsync(int id, TimeTable entry)
        {
            if (entry.fromTime >= entry.toTime)
                throw new ArgumentException("FromTime must be less than ToTime");

            using var connection = _context.GetDbConnection();

            var exists = await connection.QuerySingleOrDefaultAsync<int?>(
                "SELECT 1 FROM TimeTable WHERE Id = @Id", new { Id = id });
            if (exists != 1) return 0;

            var duplicate = await connection.QuerySingleOrDefaultAsync<int?>(
                "SELECT 1 FROM TimeTable WHERE GroupId = @GroupId AND DayOfWeek = @DayOfWeek AND Id <> @Id",
                new { entry.groupid, entry.dayOfWeek, Id = id });
            if (duplicate == 1)
                throw new ArgumentException("A timetable entry already exists for this group on this day");

            var sql = @"
                UPDATE TimeTable
                SET DayOfWeek = @DayOfWeek,
                    FromTime = @FromTime,
                    ToTime = @ToTime,
                    UpdatedDate = @UpdatedDate
                WHERE Id = @Id";

            entry.updatedDate = DateTime.UtcNow;

            var result = await connection.ExecuteAsync(sql, entry);
            return result; 
        }
        public async Task<int> DeleteTimeTableAsync(int id)
        {
            using var connection = _context.GetDbConnection();

            var exists = await connection.QuerySingleOrDefaultAsync<int?>(
                "SELECT 1 FROM TimeTable WHERE Id = @Id", new { Id = id });
            if (exists != 1) return 0;

            var sql = "DELETE FROM TimeTable WHERE Id = @Id";
            var result = await connection.ExecuteAsync(sql, new { Id = id });
            return result;
        }

    }
}