using DalilAcademy.Core.DTOs;
using DalilAcademy.Core.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace DalilAcademy.Core.Repository
{
    public interface IEnrollmentRepository
    {
        public  Task<Enrollment?> GetEnrollmentAsync(int studentId, int courseId);       
        public Task<Enrollment> AddEnrollmentAsync(Enrollment enrollment);
        public Task<IEnumerable<Enrollment>> GetEnrollmentsByStudentIdAsync(int studentId);
        public Task<IEnumerable<Enrollment>> GetEnrollmentsByCourseIdAsync(int courseId);
        public  Task<PageResultDto<EnrollmentsResponseDto>> GetAllEnrollmentsAsync(int page, int pageSize);
        public Task<bool> IsEnrolledAsync(int studentId, int courseId);
        public Task DeleteEnrollmentAsync(Enrollment enrollment);

        public  Task<Enrollment?> GetByIdAsync(int id);

        public  Task UpdateAsync(Enrollment enrollment);

    }
}
