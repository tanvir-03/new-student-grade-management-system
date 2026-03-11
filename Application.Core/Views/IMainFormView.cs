using System;
using System.Collections.Generic;

namespace Application.Core.Views
{
    public interface IMainFormView
    {
        event EventHandler AddStudent;
        event EventHandler EditStudent;
        event EventHandler DeleteStudent;
        event EventHandler ComputeGpaForRow;
        event EventHandler RefreshData;

        List<StudentRowViewData> StudentsData { get; set; }
        int GetSelectedRowIndex();
        void SelectRow(int index);
    }

    public class StudentRowViewData
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public string StudentId { get; set; }
        public string CourseCount { get; set; }
    }
}
