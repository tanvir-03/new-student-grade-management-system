using Application.Core.Models;
using Application.Core.Services;
using Application.Core.Views;
using System;
using System.Threading.Tasks;

namespace Application.Core.Presenters
{
    public class GpaReportPresenter : IPresenter
    {
        private readonly IGpaReportView _view;
        private readonly IGpaService _gpaService;
        private readonly Student _student;

        public GpaReportPresenter(IGpaReportView view, IGpaService gpaService, Student student)
        {
            _view = view ?? throw new ArgumentNullException(nameof(view));
            _gpaService = gpaService ?? throw new ArgumentNullException(nameof(gpaService));
            _student = student ?? throw new ArgumentNullException(nameof(student));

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

        private async void View_ComputeGpaAsync(object sender, EventArgs e)
        {
            await ComputeGpaAsync();
        }

        private async Task ComputeGpaAsync()
        {
            try
            {
                _view.SetProgressMaximum(100);

                // Compute GPA asynchronously using the service
                var gpaResult = await _gpaService.ComputeAsync(_student, (progress, message) =>
                {
                    _view.SetProgressMaximum(100);
                });

                // Update view with results
                _view.GPA = gpaResult.GPA.ToString("F2");
                _view.Percentage = gpaResult.Percentage.ToString("F2") + "%";
                _view.Result = gpaResult.Passed ? "Pass" : "Fail";

                _view.IncrementProgress();
            }
            catch (Exception ex)
            {
                // Error handling - could log or display error message
                System.Diagnostics.Debug.WriteLine($"Error computing GPA: {ex.Message}");
            }
            finally
            {
                _view.CompleteComputation();
            }
        }
    }
}
