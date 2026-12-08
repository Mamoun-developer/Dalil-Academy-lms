using DalilAcademy.Core.DTOs;
using DalilAcademy.Core.Entities;
using DalilAcademy.Core.Enums;
using DalilAcademy.Core.Exceptions;
using DalilAcademy.Core.Mappings;
using DalilAcademy.Core.Repository;
using DalilAcademy.Core.Service;
using DalilAcadmy.Infra.Repository;
using FluentValidation;

namespace DalilAcadmy.Infra.Service
{
    public class EnrollmentService(IEnrollmentRepository enrollmentRepository
        , IStudentRepository studentRepository
        , ICourseRepository courseRepository
        , IValidator<CreateStudentEnrollmentDto> enrollmentValidator) : IEnrollmentServices
    {
        public async Task<CourseEnrollmentResponseDto?> GetEnrollmentAsync(int studentId, int courseId)
        {
            var student = await studentRepository.GetByIdAsync(studentId)
                ?? throw new NotFoundException($"Student with ID {studentId} not found.");

            var course = await courseRepository.GetByIdAsync(courseId)
                ?? throw new NotFoundException($"Course with ID {courseId} not found.");

            var enrollment = await enrollmentRepository.GetEnrollmentAsync(studentId, courseId)
                ?? throw new NotFoundException($"Student with ID {studentId} is not enrolled in Course with ID {courseId}.");

            return enrollment.ToCourseEnrollmentResponseDto();
        }

        public async Task<CourseEnrollmentResponseDto> CreateEnrollmentAsync(int studentId, CreateStudentEnrollmentDto dto)
        {
            await enrollmentValidator.ValidateAndThrowAsync(dto);

            var student = await studentRepository.GetByIdAsync(studentId)
                ?? throw new NotFoundException($"Student with ID {studentId} not found.");

            var course = await courseRepository.GetByIdAsync(dto.CourseId)
                ?? throw new NotFoundException($"Course with ID {dto.CourseId} not found.");

            var existingEnrollment = await enrollmentRepository.GetEnrollmentAsync(studentId, dto.CourseId);

            if (existingEnrollment != null)
            {
                throw new ConflictException($"Student with ID {studentId} already enrolled in this course");
            }

            var newEnrollment = dto.ToCourseEnrollmentEntity(studentId);
            newEnrollment.Status = course.Price == 0 ? EnrollmentStatus.Paid : EnrollmentStatus.Pending;

            var savedEnrollment = await enrollmentRepository.AddEnrollmentAsync(newEnrollment);

            return savedEnrollment.ToCourseEnrollmentResponseDto();
        }

        public async Task<IEnumerable<CourseEnrollmentResponseDto>> GetEnrollmentsByStudentIdAsync(int studentId)
        {
            var student = await studentRepository.GetByIdAsync(studentId) ??
                throw new NotFoundException($"Student with ID {studentId} is not found");

            var enrollments = await enrollmentRepository.GetEnrollmentsByStudentIdAsync(studentId);
            return enrollments.Select(e => e.ToCourseEnrollmentResponseDto()).ToList();
        }

        public async Task<IEnumerable<StudentEnrollmentResponseDto>> GetEnrollmentsByCourseIdAsync(int courseId)
        {
            var course = await courseRepository.GetByIdAsync(courseId) ??
               throw new NotFoundException($"Course with ID {courseId} is not found");

            var enrollments = await enrollmentRepository.GetEnrollmentsByCourseIdAsync(courseId);
            return enrollments.Select(e => e.ToStudentEnrollmentResponsDto()).ToList();
        }

        public Task<PageResultDto<EnrollmentsResponseDto>> GetAllEnrollmentsAsync(int page, int pageSize)
        {
            return enrollmentRepository.GetAllEnrollmentsAsync(page, pageSize);
        }

        public Task<bool> IsEnrolledAsync(int studentId, int courseId)
        {
            return enrollmentRepository.IsEnrolledAsync(studentId, courseId);
        }

        public async Task DeleteEnrollmentAsync(int studentId, int courseId)
        {
            var enrollment = await enrollmentRepository.GetEnrollmentAsync(studentId, courseId) ??
                 throw new NotFoundException($"Enrollment for Student ID {studentId} in Course ID {courseId} is not found.");

            if (enrollment.Status == EnrollmentStatus.Paid)
            {
                throw new ConflictException("Cannot delete a paid enrollment.");
            }

            await enrollmentRepository.DeleteEnrollmentAsync(enrollment);
        }
    }
}