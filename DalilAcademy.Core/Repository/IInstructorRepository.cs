using DalilAcademy.Core.DTOs;
using DalilAcademy.Core.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace DalilAcademy.Core.Repository
{
    public interface IInstructorRepository
    {
        public Task<PageResultDto<InstructorResponseDto>> GetAllInstructorsAsync(int page, int pageSize);
        public Task<Instructor?> GetByIdAsync(int id);
        public Task<Instructor> AddAsync(Instructor instructor);
        public Task UpdateAsync(Instructor instructor);
        public Task DeleteAsync(Instructor instructor);
    }
}
