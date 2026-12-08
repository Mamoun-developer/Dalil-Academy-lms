using System;
using System.Collections.Generic;
using System.Text;

namespace DalilAcademy.Core.Entities
{
    public class User
    {
        public int Id { get; set; }

        public string Email { get; set; } = string.Empty;

        public string PasswordHash { get; set; } = string.Empty;
        
        public string Role { get; set; } = Roles.Student;
    }

    public class Roles
    {
        public const string Admin = "Admin", Instructor = "Instructor", Student = "Studetn";
    }
}
