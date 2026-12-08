using DalilAcademy.Core.DTOs;
using DalilAcademy.Core.Entities;
using DalilAcademy.Core.Exceptions;
using DalilAcademy.Core.Mappings;
using DalilAcademy.Core.Repository;
using DalilAcademy.Core.Service;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Text;

namespace DalilAcadmy.Infra.Service
{
    public class CourseService(
            ICourseRepository courseRepository,
            IValidator<CourseCreateDto> createValidator,
            IValidator<UpdateCourseDto> updateValidator
            ) : ICourseService
    {
        public Task<PageResultDto<CourseResponseDto>> GetPageAsync(int page, int pageSize)
        {
            return courseRepository.GetPageCoursesAsync(page, pageSize);

        }

        public async Task<CourseResponseDto?> GetByIdAsync(int id)
        {
            var course = await courseRepository.GetByIdAsync(id) ??
                throw new NotFoundException($"Course {id} is not found");
            return course?.ToCourseResponseDto();
        }

        public async Task<CourseResponseDto> CreateAsync(CourseCreateDto courseCreateDto)
        {
            await createValidator.ValidateAndThrowAsync(courseCreateDto);
            var course = courseCreateDto.ToCourse();
            var createdCourse = await courseRepository.CreateAsync(course);
            return createdCourse.ToCourseResponseDto();
        }

        public async Task<CourseResponseDto> UpdateAsync(int id, UpdateCourseDto updatedCourse)
        {
            var course = await courseRepository.GetByIdAsync(id)
                ?? throw new NotFoundException($"Course {id} is not found");
            
            await updateValidator.ValidateAndThrowAsync(updatedCourse);

            course.Title = updatedCourse.Title;
            course.Price = updatedCourse.Price;
            course.Level = updatedCourse.Level;
            course.InstructorId = updatedCourse.InstructorId;

            await courseRepository.UpdateAsync(id, course);
            return course.ToCourseResponseDto() ;
        }

        public async Task<CourseResponseDto?> DeleteAsync(int id)
        {
            var course = await courseRepository.GetByIdAsync(id) ??
                 throw new NotFoundException($"Course {id} is not found");
            course = await courseRepository.DeleteAsync(id);
            return course?.ToCourseResponseDto();
        }

        public async Task<int> CountAsync()
        {
            return await courseRepository.CountAsync();
        }

        public async Task<decimal> GetMaxPriceAsync()
        {
            return await courseRepository.GetMaxPriceAsync();
        }

        public async Task<decimal> GetMinPriceAsync()
        {
            return await courseRepository.GetMinPriceAsync();
        }

        public async Task<List<StudentResponseDto>> GetPaidStudentsByCourseIdAsync(int courseId)
        {
            var course = await courseRepository.GetByIdAsync(courseId)
                ?? throw new NotFoundException($"Course with ID {courseId} not found.");

            var students = await courseRepository.GetPaidStudentsByCourseIdAsync(courseId);
            return students.Select(s => s.ToStudentResponseDto()).ToList();
        }
    }
}
