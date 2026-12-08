using DalilAcademy.Core.DTOs;
using DalilAcademy.Core.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace DalilAcademy.Core.Repository
{
    public interface ICourseRepository
    {
        //we use Task as return type for asynchronous methods,
        //which allows the method to run asynchronously and return
        //a result in the future. This is useful for I/O-bound operations,
        //such as database queries, where we don't want to block the calling
        //thread while waiting for the operation to complete.
        public Task<PageResultDto<CourseResponseDto>> GetPageCoursesAsync(int page, int pageSize);
        public Task<Course?> GetByIdAsync(int id);
        public Task<Course> CreateAsync(Course course);
        public Task<Course> UpdateAsync(int id, Course updatedCourse);
        public Task<Course?> DeleteAsync(int id);
        public Task<int> CountAsync();
        public Task<decimal> GetMaxPriceAsync();
        public Task<decimal> GetMinPriceAsync();

        public Task<List<Student>> GetPaidStudentsByCourseIdAsync(int courseId);

    }
}
