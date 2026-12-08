
using DalilAcademy.Core.Entities;
using DalilAcademy.Core.Enums;

namespace DalilAcademy.Core.Entities
{
    //3 Tables 4 Relationships
    public class Course
    {
        public int Id { get; set; }

        public string Title { get; set; } = string.Empty;

        public decimal Price { get; set; }

        public CourseLevel Level { get; set; }
        public int InstructorId { get; set; }

        public Instructor? Instructor { get; set; }

        public List<Enrollment> Enrollments { get; set; } = new List<Enrollment>();
    }
}
