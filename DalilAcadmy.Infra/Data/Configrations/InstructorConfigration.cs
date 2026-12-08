using DalilAcademy.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace DalilAcadmy.Infra.Data.Configrations
{
    public class InstructorConfigration : IEntityTypeConfiguration<Instructor>
    {
        public void Configure(EntityTypeBuilder<Instructor> builder)
        {
            builder.HasKey(i => i.Id);
            builder.Property(i => i.Id)
                .UseIdentityByDefaultColumn();
            builder.Property(i => i.FullName)
                .IsRequired()
                .HasMaxLength(100)
                .IsUnicode();
        }
    }
}
