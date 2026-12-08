using DalilAcademy.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore.Metadata.Conventions;
using System;
using System.Collections.Generic;
using System.Text;

namespace DalilAcadmy.Infra.Data.Configrations
{
    public class EnrollmentConfigration : IEntityTypeConfiguration<Enrollment>
    {
        public void Configure(EntityTypeBuilder<Enrollment> builder)
        {
            builder.HasKey(e => e.Id);
            builder.HasIndex(e => new { e.StudentId, e.CourseId }).IsUnique();
            builder.Property(e => e.Id)
                .UseIdentityByDefaultColumn();
            builder.Property(e => e.EnrolledAt)
                .IsRequired();
            builder.HasOne(e => e.Student)
                .WithMany(s => s.Enrollments)
                .HasForeignKey(e => e.StudentId)
                .OnDelete(DeleteBehavior.Cascade);
            builder.HasOne(e => e.Course)
                .WithMany(c => c.Enrollments)
                .HasForeignKey(e => e.CourseId)
                .OnDelete(DeleteBehavior.Cascade);
            builder.Property(e => e.Status)
            .HasConversion<string>()
            .IsRequired();
        }
    
    }
}
