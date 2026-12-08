using DalilAcademy.Core.DTOs;
using DalilAcademy.Core.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace DalilAcademy.Core.DTOs
{
    public record CreateStudentEnrollmentDto(int CourseId);

    public record CourseEnrollmentResponseDto(
        int Id,
        int CourseId,
        string CourseTitle,
        DateTime EnrolledAt
       );

    public record StudentEnrollmentResponseDto(
        int Id,
        int StudentId,
        string StudentName,
        DateTime EnrolledAt);
}
