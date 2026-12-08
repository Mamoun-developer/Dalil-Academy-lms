using DalilAcademy.Core.DTOs;
using DalilAcademy.Core.Entities;
using DalilAcademy.Core.Exceptions;
using DalilAcademy.Core.Repository;
using DalilAcadmy.Infra.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace DalilAcadmy.Infra.Repository
{
    public class EnrollmentRepository(AppDbContext dbContext) : IEnrollmentRepository
    {
        public async Task<Enrollment?> GetEnrollmentAsync(int studentId, int courseId)
        {

            return await dbContext.Enrollments.Include(e => e.Course)
                .FirstOrDefaultAsync(e => e.StudentId == studentId && e.CourseId == courseId);
        }

        public async Task<Enrollment> AddEnrollmentAsync(Enrollment enrollment)
        {
            await dbContext.Enrollments.AddAsync(enrollment);
            await dbContext.SaveChangesAsync();
            await dbContext.Entry(enrollment).Reference(e => e.Course).LoadAsync();
            return enrollment;
        }

        public async Task<IEnumerable<Enrollment>> GetEnrollmentsByStudentIdAsync(int studentId)
        {
            var enrollments = await dbContext.Enrollments
                .AsNoTracking()
                .Include(e => e.Course)
                .Where(e => e.StudentId == studentId)
                .ToListAsync();

            return enrollments;
        }

        public async Task<IEnumerable<Enrollment>> GetEnrollmentsByCourseIdAsync(int courseId)
        {
            var enrollments = await dbContext.Enrollments
                .AsNoTracking()
                .Include(e => e.Student)
                .Where(e => e.CourseId == courseId)
                .ToListAsync();

            return enrollments;
        }


        public async Task<PageResultDto<EnrollmentsResponseDto>> GetAllEnrollmentsAsync(int page, int pageSize)
        {
            var count = await dbContext.Enrollments.CountAsync();

            var items = await dbContext.Enrollments
                .OrderBy(e => e.Id)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(e => new EnrollmentsResponseDto(
                    e.Id,
                    e.StudentId,
                    e.Student!.FullName,
                    e.CourseId,
                    e.Course!.Title,
                    e.Status,
                    e.EnrolledAt
                ))
                .ToListAsync();

            return new PageResultDto<EnrollmentsResponseDto>(items, count, page, pageSize);
        }

        public async Task<bool> IsEnrolledAsync(int studentId, int courseId)
        {
            return await dbContext.Enrollments
                    .AnyAsync(e => e.StudentId == studentId && e.CourseId == courseId);
        }

        public async Task DeleteEnrollmentAsync(Enrollment enrollment)
        {
            dbContext.Enrollments.Remove(enrollment);
            await dbContext.SaveChangesAsync();
        }

        public async Task<Enrollment?> GetByIdAsync(int id)
        {
            return await dbContext.Enrollments
                .Include(e => e.Course)
                .Include(e => e.Student)
                .FirstOrDefaultAsync(e => e.Id == id);
        }

        public async Task UpdateAsync(Enrollment enrollment)
        {
            dbContext.Enrollments.Update(enrollment);
            await dbContext.SaveChangesAsync();
        }


    }
}
