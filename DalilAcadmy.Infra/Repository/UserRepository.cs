using DalilAcademy.Core.Entities;
using DalilAcademy.Core.Repository;
using DalilAcadmy.Infra.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace DalilAcadmy.Infra.Repository
{
    public class UserRepository(AppDbContext appDbContext) : IUserRepository
    {
        public async Task<User?> GetByEmailAsync(string email) => await appDbContext.Users
            .AsNoTracking()
            .FirstOrDefaultAsync(u => u.Email == email);

       
    }
}
