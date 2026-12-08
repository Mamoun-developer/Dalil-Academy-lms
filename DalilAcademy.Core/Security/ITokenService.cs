using DalilAcademy.Core.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace DalilAcademy.Core.Security
{
    public interface ITokenService
    {
        (string Token, DateTime ExpiresAT) CreateToken(User user);
    }
}
