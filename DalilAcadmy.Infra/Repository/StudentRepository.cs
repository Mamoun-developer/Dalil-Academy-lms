using DalilAcademy.Core.DTOs;
using DalilAcademy.Core.Entities;
using DalilAcademy.Core.Enums;
using DalilAcademy.Core.Exceptions;
using DalilAcademy.Core.Repository;
using DalilAcadmy.Infra.Data;
using Microsoft.EntityFrameworkCore;
using Npgsql;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Security.Cryptography.X509Certificates;
using System.Text;

namespace DalilAcadmy.Infra.Repository
{
    public class StudentRepository(AppDbContext dbContext) : IStudentRepository
    {

        public async Task<PageResultDto<StudentResponseDto>> GetPageStudentsAsync(int page, int pageSize)
        {
            var count = await dbContext.Students.CountAsync();

            var items = await dbContext.Students
                .OrderBy(s => s.Id)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(s => new StudentResponseDto(s.Id, s.FullName, s.Email)).ToListAsync();

            return new PageResultDto<StudentResponseDto>(items, page, pageSize, count);
        }

        

        public async Task<Student?> GetByIdAsync(int id)
        {
            return await dbContext.Students.FindAsync(id);
        }

        public async Task<Student> CreateAsync(Student student)
        {
            try
            {
                dbContext.Students.Add(student);
                await dbContext.SaveChangesAsync();
                return student;
            }
            catch (DbUpdateException ex) when (ex.InnerException is PostgresException { SqlState: PostgresErrorCodes.UniqueViolation })
            {
                throw new ConflictException("A student with the same email already exists.");
            }
        }

        public async Task<Student?> DeleteAsync(int id)
        {
            var student = await dbContext.Students.FindAsync(id);
            if (student != null)
            {
                dbContext.Students.Remove(student);
                await dbContext.SaveChangesAsync();
            }
            return student;
        }


        public async Task<Student> UpdateAsync(int id, Student updatedStudent)
        {
            try
            {
                dbContext.Students.Update(updatedStudent);
                await dbContext.SaveChangesAsync();
                return updatedStudent;

            }
            catch (DbUpdateException ex) when (ex.InnerException is PostgresException { SqlState: PostgresErrorCodes.UniqueViolation })
            {
                throw new ConflictException("A student with the same email already exists.");
            }
        }

        
       
        public async Task<int> CountAsync()
        {
            var count = await dbContext.Students.CountAsync();
            return count;
        }

        public async Task<Student?> GetByUserIdAsync(int userId)
        {
            return await dbContext.Students.FirstOrDefaultAsync(s => s.UserId == userId);
        }

        public async Task<List<Course>> GetCoursesByUserIdAsync(int userId)
        {
            return await dbContext.Enrollments
                .AsNoTracking()
                .Where(e => e.Student.UserId == userId && e.Status == EnrollmentStatus.Paid)
                .Include(e => e.Course)
                    .ThenInclude(c => c.Instructor)
                .Select(e => e.Course!)
                .ToListAsync();
        }
    }
}
 