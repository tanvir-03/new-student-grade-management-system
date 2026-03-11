using System;

namespace Application.Core.Models
{
    public class GpaResult
    {
        public int StudentId { get; set; }
        public double GPA { get; set; } // 0.0–4.0
        public double Percentage { get; set; }
        public bool Passed { get; set; } // GPA >= 2.0
        public DateTime ComputedAt { get; set; }
    }
}
