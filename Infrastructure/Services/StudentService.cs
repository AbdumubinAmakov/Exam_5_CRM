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
    public class StudentService : IStudentService
    {
        private readonly DateContext _context = new();

        public async Task<List<Student>> GetStudentsAsync()
        {
            using var connection = _context.GetDbConnection();
            var sql = "SELECT * FROM Students ORDER BY LastName, FirstName";
            var students = await connection.QueryAsync<Student>(sql);
            return students.ToList();
        }

        public async Task<Student?> GetStudentByIdAsync(int id)
        {
            using var connection = _context.GetDbConnection();
            var sql = "SELECT * FROM Students WHERE Id = @Id";
            var student = await connection.QueryFirstOrDefaultAsync<Student>(sql, new { Id = id });
            return student;
        }
        public async Task<int> CreateStudentAsync(Student student)
        {
            using var connection = _context.GetDbConnection();

            var sql = @"
                INSERT INTO Students (FirstName, LastName, Phone, Email, CreatedDate)
                VALUES (@FirstName, @LastName, @Phone, @Email, @CreatedDate)
                RETURNING Id";

            var id = await connection.ExecuteScalarAsync<int>(sql, student);

            return id;
        }
        public async Task<int> UpdateStudentAsync(int id, Student student)
        {
            using var connection = _context.GetDbConnection();

            var sql = @"
                UPDATE Students
                SET FirstName = @FirstName,
                    LastName = @LastName,
                    Phone = @Phone,
                    Email = @Email
                WHERE Id = @Id";

            var result = await connection.ExecuteAsync(sql, student);

            return result; 
        }

        public async Task<int> DeleteStudentAsync(int id)
        {
            using var connection = _context.GetDbConnection();

            var sql = "DELETE FROM Students WHERE Id = @Id";
            var result = await connection.ExecuteAsync(sql, new { Id = id });

            return result; 
        }
    }
}