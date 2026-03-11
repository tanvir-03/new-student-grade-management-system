using System.Collections.Generic;

namespace Application.Core.Models
{
    public class Student
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string StudentId { get; set; } // e.g. "STU-2024-001"
        public List<CourseGrade> Grades { get; set; } = new List<CourseGrade>();
    }
}
