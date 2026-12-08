using DalilAcademy.Core.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace DalilAcademy.Core.DTOs
{
    public record CourseCreateDto
    (
        string Title,
        decimal Price,
        CourseLevel Level,
        int InstructorId
    );

    public record UpdateCourseDto
    (
        string Title, 
        decimal Price,
        CourseLevel Level,
        int InstructorId
    );

    public record CourseResponseDto
    (
        int Id,
        string Title, 
        decimal Price,
        CourseLevel Level,
        string? InstructorName
    );
}


