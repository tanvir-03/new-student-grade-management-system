using System;

namespace Application.Core.Views
{
    public interface IGpaReportView
    {
        event EventHandler ComputeGpaAsync;

        string StudentName { get; set; }
        string CourseCount { get; set; }
        string GPA { get; set; }
        string Percentage { get; set; }
        string Result { get; set; }

        void SetProgressMaximum(int maximum);
        void IncrementProgress();
        void ClearResults();
        void CompleteComputation();
        bool IsComputingGpa { get; }
    }
}
