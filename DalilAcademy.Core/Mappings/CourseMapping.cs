using DalilAcademy.Core.DTOs;
using DalilAcademy.Core.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace DalilAcademy.Core.Mappings
{
    public static class CourseMapping
    {
        public static CourseResponseDto ToCourseResponseDto(this Course course)
        {
            return new CourseResponseDto(course.Id, course.Title, course.Price, course.Level, course.Instructor?.FullName);
        }

        public static Course ToCourse(this CourseCreateDto courseCreateDto)
        {
            return new Course
            {
                Title = courseCreateDto.Title,
                Price = courseCreateDto.Price,
                Level = courseCreateDto.Level,
                InstructorId = courseCreateDto.InstructorId
            };
        }
    }
}
