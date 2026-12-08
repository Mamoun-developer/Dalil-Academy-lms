using DalilAcademy.Core.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace DalilAcademy.Core.Repository
{
    public interface IUserRepository
    {
        public Task<User?> GetByEmailAsync(string email);
        
    }
}
