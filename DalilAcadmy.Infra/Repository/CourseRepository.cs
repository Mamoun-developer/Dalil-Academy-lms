using DalilAcademy.Core.DTOs;
using DalilAcademy.Core.Entities;
using DalilAcademy.Core.Enums;
using DalilAcademy.Core.Exceptions;
using DalilAcademy.Core.Repository;
using DalilAcadmy.Infra.Data;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace DalilAcadmy.Infra.Repository
{
    public class CourseRepository(AppDbContext dbContext) : ICourseRepository
    {
        
        public async Task<PageResultDto<CourseResponseDto>> GetPageCoursesAsync(int page, int pageSize)
        {
            var count = await dbContext.Courses.CountAsync();
            var items =  await dbContext.Courses
                .OrderBy(c => c.Id)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(c => new CourseResponseDto(c.Id, c.Title, c.Price, c.Level, c.Instructor!.FullName))
                .ToListAsync();

            return new PageResultDto<CourseResponseDto>(items, page, pageSize, count);
        }

        public async Task<Course?> GetByIdAsync(int id)
        {
            return await dbContext.Courses.Include(c => c.Instructor).FirstOrDefaultAsync(c => c.Id == id);
        }

        public async Task<Course> CreateAsync(Course course)
        {
            try
            {
                dbContext.Courses.Add(course);
                await dbContext.SaveChangesAsync();
                await dbContext.Entry(course).Reference(c => c.Instructor).LoadAsync();
                return course;
            }
            catch (DbUpdateException ex) when (ex.InnerException is PostgresException { SqlState: PostgresErrorCodes.UniqueViolation})
            {
                throw new ConflictException("A course with the same title already exists.");
            }
        }

        public async Task<Course> UpdateAsync(int id, Course updatedCourse)
        {
            try
            {
                dbContext.Courses.Update(updatedCourse);
                await dbContext.SaveChangesAsync();
                return updatedCourse;
            }
            catch (DbUpdateException ex) when (ex.InnerException is PostgresException { SqlState: PostgresErrorCodes.UniqueViolation })
            {
                throw new ConflictException("A course with the same title already exists.");
            }

        }

        public async Task<Course?> DeleteAsync(int id)
        {
            var course = await dbContext.Courses.Include(c => c.Instructor).FirstOrDefaultAsync(c => c.Id == id);
            if (course is not null)
            {
                dbContext.Courses.Remove(course);
                await dbContext.SaveChangesAsync();
            }
            return course;
        }

        public async Task<int> CountAsync()
        {
            var count = await dbContext.Courses.CountAsync();
            return count;
        }

        public async Task<decimal> GetMaxPriceAsync()
        {
            var maxPrice = await dbContext.Courses.MaxAsync(c => c.Price);
            return maxPrice;
        }

        public async Task<decimal> GetMinPriceAsync()
        {
            var minPrice = await dbContext.Courses.MinAsync(c => c.Price);
            return minPrice;
        }

        public async Task<List<Student>> GetPaidStudentsByCourseIdAsync(int courseId)
        {
            return await dbContext.Enrollments
                .AsNoTracking()
                .Where(e => e.CourseId == courseId && e.Status == EnrollmentStatus.Paid)
                .Include(e => e.Student)
                .Select(e => e.Student!)
                .ToListAsync();
        }
    }
}
