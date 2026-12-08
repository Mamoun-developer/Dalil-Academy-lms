using DalilAcademy.Core.DTOs;
using System;
using System.Collections.Generic;
using System.Text;

namespace DalilAcademy.Core.Service
{
    public  interface IInstructorServices
    {
        public Task<PageResultDto<InstructorResponseDto>> GetAllInstructorsAsync(int page, int pageSize);
        public Task<InstructorResponseDto> GetInstructorByIdAsync(int id);
        public Task<InstructorResponseDto> CreateInstructorAsync(CreateInstructorDto dto);
        public Task UpdateInstructorAsync(int id, UpdateInstructorDto dto);
        public Task DeleteInstructorAsync(int id);
    }
}
