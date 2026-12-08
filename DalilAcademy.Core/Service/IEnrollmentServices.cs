using DalilAcademy.Core.DTOs;
using DalilAcademy.Core.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace DalilAcademy.Core.Service
{
    public interface IEnrollmentServices
    {
        public Task<CourseEnrollmentResponseDto?> GetEnrollmentAsync(int studentId, int courseId);
        public Task<CourseEnrollmentResponseDto> CreateEnrollmentAsync(int studentId, CreateStudentEnrollmentDto dto);
        public Task<IEnumerable<CourseEnrollmentResponseDto>> GetEnrollmentsByStudentIdAsync(int studentId);
        public Task<IEnumerable<StudentEnrollmentResponseDto>> GetEnrollmentsByCourseIdAsync(int courseId);
        public  Task<PageResultDto<EnrollmentsResponseDto>> GetAllEnrollmentsAsync(int page, int pageSize);
        public Task<bool> IsEnrolledAsync(int studentId, int courseId);
        public Task DeleteEnrollmentAsync(int studentId, int courseId);

    }
}
