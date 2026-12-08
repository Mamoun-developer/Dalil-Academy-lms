using DalilAcademy.Core.DTOs;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;

namespace DalilAcademy.Core.Validators
{
    public class UpdateCourseDtoValidator : AbstractValidator<UpdateCourseDto>
    {
        public UpdateCourseDtoValidator()
        {
            RuleFor(c => c.Title)
                .NotEmpty().WithMessage("Title is required.")
                .MaximumLength(100).WithMessage("Title cannot exceed 100 characters.");
            RuleFor(c => c.Price)
                .GreaterThan(0).WithMessage("Price must be a non-negative or Zero value.");
            RuleFor(c => c.Level)
                .IsInEnum().WithMessage("Level must be a valid CourseLevel enum value.");
            RuleFor(c => c.InstructorId)
                .GreaterThan(0).WithMessage("InstructorId must be a positive integer.");
        }
    }
}
