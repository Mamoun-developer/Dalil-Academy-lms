using DalilAcademy.Core.DTOs;
using DalilAcademy.Core.Exceptions;
using DalilAcademy.Core.Mappings;
using DalilAcademy.Core.Repository;
using DalilAcademy.Core.Service;
using DalilAcademy.Core.Validators;
using DalilAcadmy.Infra.Repository;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace DalilAcadmy.Infra.Service
{
    public class InstructorService
        (IInstructorRepository instructorRepository
        ,IValidator<CreateInstructorDto> createInstructorValidator
        ,IValidator<UpdateInstructorDto> updateInstructorValidator) : IInstructorServices
    {
        public async Task<InstructorResponseDto> CreateInstructorAsync(CreateInstructorDto dto)
        {
            await createInstructorValidator.ValidateAndThrowAsync(dto);

            var instructor = dto.ToInstructorEntity();

            var savedInstructor = await instructorRepository.AddAsync(instructor);

            return savedInstructor.ToInstructorResponseDto();
        }

        public async Task DeleteInstructorAsync(int id)
        {
            var instructor = await instructorRepository.GetByIdAsync(id) ??
                throw new NotFoundException($"Instructor with ID {id} is not found.");

            await instructorRepository.DeleteAsync(instructor);
        }

        public Task<PageResultDto<InstructorResponseDto>> GetAllInstructorsAsync(int page, int pageSize)
        {
            return instructorRepository.GetAllInstructorsAsync(page, pageSize);
        }

        public async Task<InstructorResponseDto> GetInstructorByIdAsync(int id)
        {
            var instructor = await instructorRepository.GetByIdAsync(id)
            ?? throw new NotFoundException($"Instructor with ID {id} is not found.");

            return instructor.ToInstructorResponseDto();
        }

        public async Task UpdateInstructorAsync(int id, UpdateInstructorDto dto)
        {
            await updateInstructorValidator.ValidateAndThrowAsync(dto);

            var instructor = await instructorRepository.GetByIdAsync(id)
                ?? throw new NotFoundException($"Instructor with ID {id} is not found.");

            instructor.FullName = dto.FullName;

            await instructorRepository.UpdateAsync(instructor);
        }
    }
}
