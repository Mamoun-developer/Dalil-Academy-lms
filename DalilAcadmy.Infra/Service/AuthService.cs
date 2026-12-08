using DalilAcademy.Core.DTOs;
using DalilAcademy.Core.Entities;
using DalilAcademy.Core.Exceptions;
using DalilAcademy.Core.Repository;
using DalilAcademy.Core.Security;
using DalilAcademy.Core.Service;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;
using static DalilAcademy.Core.DTOs.Auth;

namespace DalilAcadmy.Infra.Service
{
    public class AuthService(
        IUserRepository users, 
        IPasswordHasher hasher, 
        ITokenService tokens
        ,IStudentRepository studentRepository
        ,IValidator<RegisterDto> registerValidator) : IAuthService
    {
        public async Task<LoginResponseDto> LoginAsync(Auth.LoginRequestDto dto)
        {
            var user = await users.GetByEmailAsync(dto.Email);

            if (user is null || !hasher.Verify(dto.Password, user.PasswordHash)) 
            {
                throw new UnauthorizedAccessException("Invalid email or password");
            }

            var (token, expiresAt) = tokens.CreateToken(user);
            return new LoginResponseDto(token, expiresAt);
        }

        public async Task<LoginResponseDto> RegisterAsync(RegisterDto dto)
        {
            await registerValidator.ValidateAndThrowAsync(dto);

            var existingUser = await users.GetByEmailAsync(dto.Email);
            if (existingUser is not null)
            {
                throw new ConflictException($"User with email '{dto.Email}' already exists.");
            }

            var user = new User
            {
                Email = dto.Email,
                PasswordHash = hasher.Hash(dto.Password),
                Role = Roles.Student
            };

            var student = new Student
            {
                FullName = dto.FullName,
                Email = dto.Email,
                User = user
            };

            await studentRepository.CreateAsync(student);  

            var (token, expiresAt) = tokens.CreateToken(user);
            return new LoginResponseDto(token, expiresAt);
        }
    }
}

