using DalilAcademy.Core.DTOs;
using DalilAcademy.Core.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace DalilAcademy.Core.Mappings
{
    public static class StudentMapping
    {
        public static StudentResponseDto ToStudentResponseDto(this Student student)
        {
            return new StudentResponseDto(
                student.Id,
                student.FullName,
                student.Email
            );
        }

        public static Student ToStudentEntity(this CreateStudentDto createStudentDto)
        {
            return new  Student
            {
                FullName = createStudentDto.FullName,
                Email = createStudentDto.Email
            };
        }

        public static void UpdateStudentEntity(this UpdateStudentDto updateStudentDto, Student student)
        {
            student.FullName = updateStudentDto.FullName;
            student.Email = updateStudentDto.Email;
        }
    }
}
