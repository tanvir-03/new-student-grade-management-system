using System;
using System.Collections.Generic;

namespace Application.Core.Views
{
    public interface IStudentEditorView
    {
        event EventHandler SaveStudent;
        event EventHandler CancelEdit;

        string StudentName { get; set; }
        string StudentId { get; set; }
        List<GradeViewData> Grades { get; set; }
        void ClearForm();
    }

    public class GradeViewData
    {
        public string CourseName { get; set; }
        public int Credits { get; set; }
        public int Marks { get; set; }
    }
}
