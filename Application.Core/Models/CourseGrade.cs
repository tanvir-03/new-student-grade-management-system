namespace Application.Core.Models
{
    public class CourseGrade
    {
        public string CourseName { get; set; }
        public int Credits { get; set; } // 1–4
        public double Marks { get; set; } // 0–100
    }
}
