using DalilAcademy.Core.Entities;
using DalilAcademy.Core.Enums;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace DalilAcadmy.Infra.Data
{
    public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options) //options has the connection string and other configurations as database provider, and it is passed to the base DbContext class constructor.
    {
        public DbSet<Course> Courses => Set<Course>();
        public DbSet<Student> Students => Set<Student>();
        public DbSet<Instructor> Instructors => Set<Instructor>();
        public DbSet<Enrollment> Enrollments => Set<Enrollment>();
        public DbSet<User> Users => Set<User>();

        public DbSet<Payment> Payments => Set<Payment>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly); // Apply all configurations from the current assembly
        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSeeding((context, _) =>
            {
                if (!context.Set<Instructor>().Any())
                {
                    var ahmad = new Instructor() { FullName = "Ahmad Ali" };
                    var mamoun = new Instructor() { FullName = "Mamoun Haimour" };

                    context.Set<Course>().AddRange(
                        new Course { Title = "C# Course", Price = 50, Level = CourseLevel.Advanced, Instructor = ahmad },
                        new Course { Title = "Asp.net Api", Price = 100, Level = CourseLevel.Beginner, Instructor = mamoun }
                    );

                    context.SaveChanges();
                }

                if (!context.Set<Student>().Any())
                {
                    var samer = new Student() { FullName = "Samer Ahmad", Email = "Samer@gmail.com" };
                    var muna = new Student() { FullName = "Muna Ali", Email = "Muna@gmail.com" };

                    context.Set<Enrollment>().AddRange(
                        new Enrollment { CourseId = 1, Student = samer, EnrolledAt = DateTime.UtcNow },
                        new Enrollment { CourseId = 2, Student = muna, EnrolledAt = DateTime.UtcNow }
                    );

                    context.SaveChanges();
                }

                if (!context.Set<User>().Any())
                {
                    
                    context.Set<User>().Add(new User
                    {
                        Email = "admin@dalil.jo",
                        Role = Roles.Admin,
                        PasswordHash = BCrypt.Net.BCrypt.HashPassword("Admin@123")
                    });
                    context.SaveChanges();
                }
            });
        }
    }
}
