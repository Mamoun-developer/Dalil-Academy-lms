using DalilAcademy.Core.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace DalilAcademy.Core.DTOs
{
    public record EnrollmentsResponseDto(
            int Id,
            int StudentId,
            string StudentName,
            int CourseId,
            string CourseTitle,
            EnrollmentStatus Status, 
            DateTime EnrolledAt);
}
