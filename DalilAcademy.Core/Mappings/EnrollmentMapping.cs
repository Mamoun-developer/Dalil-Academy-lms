using DalilAcademy.Core.DTOs;
using DalilAcademy.Core.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace DalilAcademy.Core.Mappings
{
    public static class EnrollmentMapping
    {
        public static EnrollmentsResponseDto ToEnrollmentsResponseDto(this Enrollment enrollment)
        {
            return new EnrollmentsResponseDto(
                Id: enrollment.Id,
                StudentId: enrollment.StudentId,
                StudentName: enrollment.Student?.FullName ?? "N/A",
                CourseId: enrollment.CourseId,
                CourseTitle: enrollment.Course?.Title ?? "N/A",
                Status: enrollment.Status,
                EnrolledAt: enrollment.EnrolledAt
            );
        }

         
    }
}
