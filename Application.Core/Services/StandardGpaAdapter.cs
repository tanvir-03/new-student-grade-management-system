using Application.Core.Models;
using System;

namespace Application.Core.Services
{
    public class StandardGpaAdapter : IGpaAdapter
    {
        public GpaResult ComputeGpa(Student student, Action<int, string> onProgress)
        {
            if (student == null)
                throw new ArgumentNullException(nameof(student));

            if (student.Grades == null || student.Grades.Count == 0)
            {
                onProgress?.Invoke(0, "No grades found for student");
                return new GpaResult
                {
                    StudentId = student.Id,
                    GPA = 0,
                    Percentage = 0,
                    Passed = false,
                    ComputedAt = DateTime.Now
                };
            }

            onProgress?.Invoke(0, "Calculating GPA...");

            // GPA Calculation: (Sum of (Marks * Credits)) / (Sum of Credits)
            double totalMarksCredits = 0;
            int totalCredits = 0;

            foreach (var grade in student.Grades)
            {
                totalMarksCredits += grade.Marks * grade.Credits;
                totalCredits += grade.Credits;
            }

            if (totalCredits == 0)
            {
                onProgress?.Invoke(50, "No valid credits found");
                return new GpaResult
                {
                    StudentId = student.Id,
                    GPA = 0,
                    Percentage = 0,
                    Passed = false,
                    ComputedAt = DateTime.Now
                };
            }

            // Calculate percentage (average marks weighted by credits)
            double percentage = totalMarksCredits / totalCredits;

            // Convert to 4.0 scale: (percentage / 25.0)
            // This assumes a 100-point scale maps to 4.0
            double gpa = percentage / 25.0;

            // Cap GPA at 4.0
            if (gpa > 4.0)
                gpa = 4.0;

            // Pass if GPA >= 2.0
            bool isPassed = gpa >= 2.0;

            onProgress?.Invoke(100, "GPA calculation complete");

            return new GpaResult
            {
                StudentId = student.Id,
                GPA = gpa,
                Percentage = percentage,
                Passed = isPassed,
                ComputedAt = DateTime.Now
            };
        }
    }
}
