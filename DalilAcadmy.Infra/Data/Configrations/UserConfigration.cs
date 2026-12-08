using DalilAcademy.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace DalilAcadmy.Infra.Data.Configrations
{
    public class UserConfigration : IEntityTypeConfiguration<User>
    {
        public void Configure(EntityTypeBuilder<User> builder)
        {
            builder.HasKey(u =>  u.Id);
            builder.Property(u => u.Id)
                .UseIdentityByDefaultColumn();
            builder.Property(u => u.Email)
                .IsRequired()
                .HasMaxLength(128);
            builder.Property(u => u.PasswordHash)
                .IsRequired();
            builder.HasIndex(u => u.Email)
                .IsUnique();
            builder.Property(u => u.Role)
                .HasMaxLength(20);

        }
    }
}
