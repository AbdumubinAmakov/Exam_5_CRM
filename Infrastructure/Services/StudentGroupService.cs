using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Dapper;
using Domain.DTO;
using Domain.Entities;
using Infrastructure.Context;
using Infrastructure.Interfaces;

namespace Infrastructure.Services
{
    public class StudentGroupService : IStudentGroupService
    {
        private readonly DateContext _context = new();

        public async Task<int> AddStudentToGroupAsync(int groupId, int studentId)
        {
            using var connection = _context.GetDbConnection();

            var studentExists = await connection.QuerySingleOrDefaultAsync<int>(
                "SELECT 1 FROM Students WHERE Id = @StudentId",
                new { StudentId = studentId });
            if (studentExists != 1)
                throw new ArgumentException("Student does not exist", nameof(studentId));

            var groupExists = await connection.QuerySingleOrDefaultAsync<int>(
                "SELECT 1 FROM Groups WHERE Id = @GroupId",
                new { GroupId = groupId });
            if (groupExists != 1)
                throw new ArgumentException("Group does not exist", nameof(groupId));

            var alreadyInGroup = await connection.QuerySingleOrDefaultAsync<int>(
                "SELECT 1 FROM StudentGroups WHERE StudentId = @StudentId AND GroupId = @GroupId",
                new { StudentId = studentId, GroupId = groupId });
            if (alreadyInGroup == 1)
                throw new InvalidOperationException("Student is already in the group");

            var sql = @"
                INSERT INTO StudentGroups (StudentId, GroupId, JoinedDate)
                VALUES (@StudentId, @GroupId, @JoinedDate)
                RETURNING Id";

            var id = await connection.ExecuteScalarAsync<int>(sql, new
            {
                StudentId = studentId,
                GroupId = groupId,
                JoinedDate = DateTime.UtcNow
            });

            return id;
        }

        public async Task<int> RemoveStudentFromGroupAsync(int groupId, int studentId)
        {
            using var connection = _context.GetDbConnection();

            var sql = "DELETE FROM StudentGroups WHERE StudentId = @StudentId AND GroupId = @GroupId";
            var result = await connection.ExecuteAsync(sql, new { StudentId = studentId, GroupId = groupId });

            return result; 
        }

        public async Task<List<StudentInGroupDTO>> GetStudentsInGroupDetailsAsync(int groupId)
        {
            using var connection = _context.GetDbConnection();

            var sql = @"SELECT s.Id AS StudentId,
               s.FirstName || ' ' || s.LastName AS FullName,
               s.Phone,
               s.Email
                FROM Students s
                JOIN StudentGroups sg ON sg.StudentId = s.Id
                WHERE sg.GroupId = @GroupId
                ORDER BY s.FirstName, s.LastName";

            var students = await connection.QueryAsync<StudentInGroupDTO>(sql, new { GroupId = groupId });
            return students.ToList();
        }
    }
}