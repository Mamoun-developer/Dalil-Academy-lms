using DalilAcademy.Core.DTOs;
using DalilAcademy.Core.Entities;
using DalilAcademy.Core.Exceptions;
using DalilAcademy.Core.Mappings;
using DalilAcademy.Core.Repository;
using DalilAcademy.Core.Service;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;

namespace DalilAcadmy.Infra.Service
{
    public class StudentService(
        IStudentRepository studentRepository,
        ICourseRepository courseRepository,
        IValidator<CreateStudentDto> createStudentValidator,
        IValidator<UpdateStudentDto> updateStudentValidator
        ) : IStudentService
    {

        public Task<PageResultDto<StudentResponseDto>> GetPageStudentsAsync(int page, int pageSize)
        {
            return studentRepository.GetPageStudentsAsync(page, pageSize);
        }

        public async Task<StudentResponseDto?> GetByIdAsync(int id)
        {
            var student = await studentRepository.GetByIdAsync(id) 
                ?? throw new NotFoundException($"Student with ID {id} not found.");
            return student?.ToStudentResponseDto();
        }

        public async Task<StudentResponseDto> CreateAsync(CreateStudentDto createStudentDto)
        {
            await createStudentValidator.ValidateAndThrowAsync(createStudentDto);
            var student = createStudentDto.ToStudentEntity();
            var createdStudent = await studentRepository.CreateAsync(student);
            return createdStudent.ToStudentResponseDto();
        }

        public async Task<StudentResponseDto> UpdateAsync(int id, UpdateStudentDto updateStudentDto)
        {
            
            var student = await studentRepository.GetByIdAsync(id) 
                ?? throw new NotFoundException($"Student with ID {id} not found.");

            await updateStudentValidator.ValidateAndThrowAsync(updateStudentDto);

            student.FullName = updateStudentDto.FullName;
            student.Email = updateStudentDto.Email;

            await studentRepository.UpdateAsync(id, student);
            return student.ToStudentResponseDto();
        }

        public async Task<StudentResponseDto?> DeleteAsync(int id)
        {
            var student = await studentRepository.DeleteAsync(id) 
                ?? throw new NotFoundException($"Student with ID {id} not found.");
            return student?.ToStudentResponseDto();
        }

        public async Task<int> CountAsync()
        {
            return await studentRepository.CountAsync();
        }

        public async Task<StudentResponseDto?> GetByUserIdAsync(int userId)
        {
            var student = await studentRepository.GetByUserIdAsync(userId)
               ?? throw new NotFoundException($"user with id {userId} is not found");

            var existingUser = student.ToStudentResponseDto();

            return existingUser;
        }

        public async Task<List<CourseResponseDto>> GetCoursesByUserIdAsync(int userId)
        {
            var student = await studentRepository.GetByUserIdAsync(userId)
                ?? throw new NotFoundException($"Student with user id {userId} is not found");

            var courses = await studentRepository.GetCoursesByUserIdAsync(userId);
            return courses.Select(c => c.ToCourseResponseDto()).ToList();
        }
    }
}
