using DalilAcademy.Core.DTOs;
using DalilAcademy.Core.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace DalilAcademy.Core.Service
{
    public interface ICourseService
    {
        public Task<PageResultDto<CourseResponseDto>> GetPageAsync(int page, int pageSize);
        public Task<CourseResponseDto?> GetByIdAsync(int id);
        public Task<CourseResponseDto> CreateAsync(CourseCreateDto courseCreateDto);
        public Task<CourseResponseDto> UpdateAsync(int id, UpdateCourseDto updatedCourse);
        public Task<CourseResponseDto?> DeleteAsync(int id);
        public Task<int> CountAsync();
        public Task<decimal> GetMaxPriceAsync();
        public Task<decimal> GetMinPriceAsync();

        public Task<List<StudentResponseDto>> GetPaidStudentsByCourseIdAsync(int courseId);

    }
}
