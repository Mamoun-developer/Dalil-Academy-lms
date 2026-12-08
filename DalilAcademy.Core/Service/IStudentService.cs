using DalilAcademy.Core.DTOs;
using DalilAcademy.Core.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace DalilAcademy.Core.Service
{
    public interface IStudentService
    {
        public Task<PageResultDto<StudentResponseDto>> GetPageStudentsAsync(int page,int pageSize);
        public Task<StudentResponseDto?> GetByIdAsync(int id);
        public Task<StudentResponseDto> CreateAsync(CreateStudentDto createStudentDto);
        public Task<StudentResponseDto> UpdateAsync(int id, UpdateStudentDto updateStudentDto);
        public Task<StudentResponseDto?> DeleteAsync(int id);
        public Task<int> CountAsync();
        public Task<StudentResponseDto?> GetByUserIdAsync(int userId);
        public Task<List<CourseResponseDto>> GetCoursesByUserIdAsync(int userId);
    }

}
