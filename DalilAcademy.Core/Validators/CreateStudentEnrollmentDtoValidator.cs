using DalilAcademy.Core.DTOs;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;

namespace DalilAcademy.Core.Validators
{
    public  class CreateStudentEnrollmentDtoValidator : AbstractValidator<CreateStudentEnrollmentDto>
    {
        public CreateStudentEnrollmentDtoValidator()
        {
            RuleFor(c => c.CourseId)
                .NotEmpty().WithMessage("CourseId can not be empty")
                .GreaterThan(0).WithMessage("CourseId should be grater than 0");
        }

       
    }
}
