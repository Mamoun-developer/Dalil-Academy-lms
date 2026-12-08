using System;
using System.Collections.Generic;
using System.Text;

namespace DalilAcademy.Core.DTOs
{
    public record CreateInstructorDto
        (string FullName);

    public record UpdateInstructorDto
        (string FullName);

    public record InstructorResponseDto
        (int Id, string FullName);
}
