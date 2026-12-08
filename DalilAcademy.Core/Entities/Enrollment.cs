using System;
using System.Collections.Generic;
using System.Text;
using DalilAcademy.Core.Entities;
using DalilAcademy.Core.Enums;

namespace DalilAcademy.Core.Entities
{
    public class Enrollment
    {
        public int Id { get; set; }

        public int StudentId { get; set; }

        public int CourseId { get; set; }

        public Student? Student { get; set; }

        public Course? Course { get; set; }

        public EnrollmentStatus Status { get; set; } = EnrollmentStatus.Pending;

        public DateTime EnrolledAt { get; set; }
    }
}
