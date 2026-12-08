using DalilAcademy.Core.DTOs;
using DalilAcademy.Core.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace DalilAcademy.Core.Repository
{
    public interface IStudentRepository
    {
        public Task<PageResultDto<StudentResponseDto>> GetPageStudentsAsync(int page, int pageSize); 
        public Task<Student?> GetByIdAsync(int id);
        public Task<Student> CreateAsync(Student student);
        public Task<Student> UpdateAsync(int id, Student updatedStudent);
        public Task<Student?> DeleteAsync(int id);
        public Task<int> CountAsync();

        public Task<Student?> GetByUserIdAsync(int userId);
        public Task<List<Course>> GetCoursesByUserIdAsync(int userId);

    }
}
