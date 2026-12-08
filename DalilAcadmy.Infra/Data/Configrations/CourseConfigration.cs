using DalilAcademy.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace DalilAcadmy.Infra.Data.Configrations
{
    public class CourseConfigration : IEntityTypeConfiguration<Course>
    {
        public void Configure(EntityTypeBuilder<Course> builder)
        {
            builder.HasKey(c => c.Id);
            builder.Property(c => c.Id)
                .UseIdentityByDefaultColumn();
            builder.Property(c => c.Title)
                .IsRequired()
                .HasMaxLength(100)
                .IsUnicode();
            builder.HasIndex(c => c.Title)
                .IsUnique();
            builder.Property(c => c.Price)
                .HasPrecision(10, 2);
            builder.Property(c => c.Level)
                .HasConversion<string>()
                .IsRequired()
                .HasMaxLength(20)
                .IsUnicode(false);
            builder.HasOne(c => c.Instructor)
                .WithMany(i => i.Courses)
                .HasForeignKey(c => c.InstructorId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
