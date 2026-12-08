using DalilAcademy.Core.DTOs;
using DalilAcademy.Core.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace DalilAcademy.Core.Mappings
{
    public static class StudentEnrollmentsMapping
    {
        public static CourseEnrollmentResponseDto ToCourseEnrollmentResponseDto(this Enrollment enrollment)
        {
            return new CourseEnrollmentResponseDto(
                enrollment.Id,
                enrollment.CourseId,
                enrollment.Course?.Title ?? string.Empty,
                enrollment.EnrolledAt
            );
        }

        public static Enrollment ToCourseEnrollmentEntity(this CreateStudentEnrollmentDto dto, int studentId)
        {
            return new Enrollment
            {
                StudentId = studentId,
                CourseId = dto.CourseId,
                EnrolledAt = DateTime.UtcNow 
            };
        }

        public static StudentEnrollmentResponseDto ToStudentEnrollmentResponsDto(this Enrollment enrollment)
        {
            return new StudentEnrollmentResponseDto(
                enrollment.Id,
                enrollment.StudentId,
                enrollment.Student?.FullName ?? string.Empty,
                enrollment.EnrolledAt
                );
        }

         
    }
}
