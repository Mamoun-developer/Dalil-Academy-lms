using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace DalilAcademy.Core.DTOs
{
    public record RegisterDto
        (string Password, string Email, string FullName);

}
