using System;
using System.Threading;
using UI.WinForms.Forms;
using UI.WinForms.Presenters;

namespace UI.WinForms.Presenters
{
    public class GpaReportPresenter
    {
        private readonly GpaReportForm _view;
        private readonly StudentData _student;

        public GpaReportPresenter(GpaReportForm view, StudentData student)
        {
            _view = view;
            _student = student;
            
            // Subscribe to compute event
            _view.ComputeGpaAsync += View_ComputeGpaAsync;
            
            OnViewLoading();
        }

        public void OnViewLoading()
        {
            // Display student info
            _view.StudentName = _student.Name;
            _view.CourseCount = _student.Grades.Count.ToString();
        }

        private void View_ComputeGpaAsync(object sender, EventArgs e)
        {
            // Run computation on background thread
            ThreadPool.QueueUserWorkItem(_ => ComputeGpaAsync());
        }

        private void ComputeGpaAsync()
        {
            try
            {
                _view.SetProgressMaximum(1);
                
                // Calculate GPA
                var gpaResult = CalculateGPA(_student);
                
                // Update view (Control.Invoke is already handled in form)
                _view.GPA = gpaResult.GPA.ToString("F2");
                _view.Percentage = gpaResult.Percentage.ToString("F2") + "%";
                _view.Result = gpaResult.IsPassed ? "Pass" : "Fail";
                
                _view.IncrementProgress();
            }
            catch (Exception ex)
            {
                // Error handling
            }
            finally
            {
                _view.CompleteComputation();
            }
        }

        private GpaResult CalculateGPA(StudentData student)
        {
            if (student.Grades.Count == 0)
            {
                return new GpaResult { GPA = 0, Percentage = 0, IsPassed = false };
            }

            // GPA Calculation: (Sum of (Marks * Credits)) / (Sum of Credits)
            double totalMarksCredits = 0;
            int totalCredits = 0;

            foreach (var grade in student.Grades)
            {
                totalMarksCredits += grade.Marks * grade.Credits;
                totalCredits += grade.Credits;
            }

            // GPA on 4.0 scale: (totalMarksCredits / totalCredits) / 25
            // (assuming marks are out of 100, credits 1-4)
            double percentage = totalMarksCredits / totalCredits;
            double gpa = percentage / 25.0; // Convert to 4.0 scale
            
            if (gpa > 4.0)
                gpa = 4.0;

            bool isPassed = percentage >= 50; // Assume 50% is pass

            return new GpaResult
            {
                GPA = gpa,
                Percentage = percentage,
                IsPassed = isPassed
            };
        }
    }

    public class GpaResult
    {
        public double GPA { get; set; }
        public double Percentage { get; set; }
        public bool IsPassed { get; set; }
    }
}
