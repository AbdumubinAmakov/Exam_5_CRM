using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Dapper;
using Domain.DTO;
using Domain.Entities;
using Infrastructure.Context;
using Infrastructure.Interfaces;

namespace Infrastructure.Services;

public class ProgressBookService : IProgressBookService
{
    private readonly DateContext _context = new();

    public async Task<int> CreateProgressAsync(CreateProgressBookDTO dto)
        {
            if (dto.Grade < 1 || dto.Grade > 5)
                throw new ArgumentException("Grade must be between 1 and 5", nameof(dto.Grade));

            if (dto.LateMinutes < 0 || dto.LateMinutes > 120)
                throw new ArgumentException("LateMinutes must be between 0 and 120", nameof(dto.LateMinutes));

            using var connection = _context.GetDbConnection();

            var sqlStudent = @"SELECT 1 FROM Students WHERE Id = @StudentId";
            var studentExists = await connection.QuerySingleOrDefaultAsync<int?>(sqlStudent, new { dto.StudentId });
            if (studentExists != 1)
                throw new ArgumentException("Student does not exist", nameof(dto.StudentId));

            var sqlGroup = @"SELECT 1 FROM StudentGroups WHERE StudentId = @StudentId AND GroupId = @GroupId";
            var inGroup = await connection.QuerySingleOrDefaultAsync<int?>(sqlGroup, new { dto.StudentId, dto.GroupId });
            if (inGroup != 1)
                throw new ArgumentException("Student is not in the group");

            var sqlTimetable = @"SELECT 1 FROM TimeTable WHERE GroupId = @GroupId";
            var timetableExists = await connection.QuerySingleOrDefaultAsync<int?>(sqlTimetable, new { dto.GroupId });
            if (timetableExists != 1)
                throw new ArgumentException("No timetable for this group");

            var progress = new ProgressBook
            {
                StudentId = dto.StudentId,
                GroupId = dto.GroupId,
                Grade = dto.Grade,
                IsAttended = dto.IsAttended,
                Date = DateTime.UtcNow,
                Notes = dto.Notes,
                LateMinutes = dto.LateMinutes,
                UpdateByUserId = dto.UpdateByUserId
            };

            var sqlInsert = @"
                INSERT INTO ProgressBook
                (Grade, StudentId, IsAttended, Date, GroupId, Notes, LateMinutes, UpdateByUserId)
                VALUES
                (@Grade, @StudentId, @IsAttended, @Date, @GroupId, @Notes, @LateMinutes, @UpdateByUserId)
                RETURNING Id";

            var id = await connection.ExecuteScalarAsync<int>(sqlInsert, progress);

            return id;
        }

    public async Task<int> UpdateProgressAsync(int id, ProgressBook progress)
    {
        if (progress.Grade < 1 || progress.Grade > 5)
            throw new ArgumentException("Grade must be between 1 and 5", nameof(progress.Grade));

        if (progress.LateMinutes < 0 || progress.LateMinutes > 120)
            throw new ArgumentException("LateMinutes must be between 0 and 120", nameof(progress.LateMinutes));

        using var connection = _context.GetDbConnection();

        var exists = await connection.QuerySingleOrDefaultAsync<int?>(
            "SELECT 1 FROM ProgressBook WHERE Id = @Id",
            new { Id = id });
        if (exists != 1)
            return 0;

        var sqlUpdate = @"
            UPDATE ProgressBook
            SET Grade = @Grade,
                IsAttended = @IsAttended,
                Date = @Date,
                Notes = @Notes,
                LateMinutes = @LateMinutes,
                UpdateByUserId = @UpdateByUserId
            WHERE Id = @Id";

        var result = await connection.ExecuteAsync(sqlUpdate, progress);

        return result;
    }

    public async Task<List<ProgressBook>> GetStudentProgressAsync(int studentId)
    {
        using var connection = _context.GetDbConnection();
        var sql = "SELECT * FROM ProgressBook WHERE StudentId = @StudentId ORDER BY Date";
        var list = await connection.QueryAsync<ProgressBook>(sql, new { StudentId = studentId });
        return list.ToList();
    }

    public async Task<List<ProgressBook>> GetGroupProgressAsync(int groupId)
    {
        using var connection = _context.GetDbConnection();
        var sql = "SELECT * FROM ProgressBook WHERE GroupId = @GroupId ORDER BY Date";
        var list = await connection.QueryAsync<ProgressBook>(sql, new { GroupId = groupId });
        return list.ToList();
    }

    public async Task<StudentAverageDTO> GetStudentAverageGradeAsync(int studentId)
    {
        using var connection = _context.GetDbConnection();

        var studentExists = await connection.QuerySingleOrDefaultAsync<int>(
            "SELECT 1 FROM Students WHERE Id = @StudentId",
            new { StudentId = studentId });
        if (studentExists != 1)
            throw new ArgumentException("Student does not exist", nameof(studentId));

        var sql = @"
            SELECT s.Id AS StudentId,
                   s.FirstName || ' ' || s.LastName AS FullName,
                   AVG(CAST(p.Grade AS FLOAT)) AS AverageGrade
            FROM Students s
            JOIN ProgressBook p ON p.StudentId = s.Id
            WHERE s.Id = @StudentId
            GROUP BY s.Id, s.FirstName, s.LastName";

        var result = await connection.QuerySingleOrDefaultAsync<StudentAverageDTO>(sql, new { StudentId = studentId });

        return result ?? new StudentAverageDTO
        {
            StudentId = studentId,
            FullName = "",
            AverageGrade = 0
        };
    }

}