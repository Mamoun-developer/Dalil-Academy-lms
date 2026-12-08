using DalilAcademy.Core.DTOs;
using DalilAcademy.Core.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace DalilAcademy.Core.Mappings
{
    public static class InstructorMapping
    {
       
        public static InstructorResponseDto ToInstructorResponseDto(this Instructor instructor)
        {
            return new InstructorResponseDto(instructor.Id, instructor.FullName);
        }

        public static Instructor ToInstructorEntity(this CreateInstructorDto createInstructorDto)
        {
            return new Instructor
            {
                FullName = createInstructorDto.FullName
            };
        }

         
    }
}
