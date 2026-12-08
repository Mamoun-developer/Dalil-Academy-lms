using DalilAcademy.Core.DTOs;
using DalilAcademy.Core.Entities;
using DalilAcademy.Core.Exceptions;
using DalilAcademy.Core.Repository;
using DalilAcadmy.Infra.Data;
using Microsoft.EntityFrameworkCore;
using Npgsql;
using System;
using System.Collections.Generic;
using System.Text;

namespace DalilAcadmy.Infra.Repository
{
    public class InstructorRepository(AppDbContext appDbContext) : IInstructorRepository
    {
        public async Task<Instructor> AddAsync(Instructor instructor)
        {
            appDbContext.Instructors.Add(instructor);
            await appDbContext.SaveChangesAsync();
            return instructor;
        }

        public async Task DeleteAsync(Instructor instructor)
        {
            appDbContext.Remove(instructor);
            await appDbContext.SaveChangesAsync();
        }
        

        public async Task<PageResultDto<InstructorResponseDto>> GetAllInstructorsAsync(int page, int pageSize)
        {
            var count = await appDbContext.Instructors.CountAsync();

            var items = await appDbContext.Instructors
                .OrderBy(i => i.Id)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(i => new InstructorResponseDto(i.Id, i.FullName)).ToListAsync();

            return new PageResultDto<InstructorResponseDto>(items, page, pageSize, count);
        }

        public async Task<Instructor?> GetByIdAsync(int id)
        {
            return await appDbContext.Instructors.FindAsync(id);
        }

        public async Task UpdateAsync(Instructor instructor)
        {
            // We do not need to explicitly call appDbContext.Instructors.Update(instructor) here.
            // Since the instructor entity was fetched from the database (via GetByIdAsync in the service layer),
            // it is already being tracked by the EF Core Change Tracker.
            // Any modifications made to its properties are automatically detected.
            // Calling SaveChangesAsync() directly ensures an optimized SQL UPDATE query is generated,
            // updating only the modified columns rather than all columns.

            await appDbContext.SaveChangesAsync();
        }
    }
}
