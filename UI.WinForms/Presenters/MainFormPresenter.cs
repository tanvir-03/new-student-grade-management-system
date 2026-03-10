using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using UI.WinForms.Forms;

namespace UI.WinForms.Presenters
{
    public class MainFormPresenter
    {
        private readonly MainForm _view;
        private List<StudentData> _students = new List<StudentData>();

        public MainFormPresenter(MainForm view)
        {
            _view = view;

            // Subscribe to view events
            _view.AddStudent += View_AddStudent;
            _view.EditStudent += View_EditStudent;
            _view.DeleteStudent += View_DeleteStudent;
            _view.ComputeGpaForRow += View_ComputeGpaForRow;
            _view.RefreshData += View_RefreshData;
        }

        public void OnViewLoading()
        {
            LoadStudents();
        }

        private void LoadStudents()
        {
            // For now, use dummy data or load from storage
            // _students = GetStudentsFromStorage();

            _view.StudentsData = _students.Select(s => new StudentRowData
            {
                Id = s.Id.ToString(),
                Name = s.Name,
                StudentId = s.StudentId,
                CourseCount = s.Grades.Count.ToString()
            }).ToList();
        }

        private void View_AddStudent(object sender, EventArgs e)
        {
            var studentForm = new StudentEditorForm();
            var studentPresenter = new StudentEditorPresenter(studentForm);

            if (studentForm.ShowDialog() == DialogResult.OK)
            {
                // Get data from presenter and add to list
                var newStudent = new StudentData
                {
                    Id = _students.Count > 0 ? _students.Max(s => s.Id) + 1 : 1,
                    Name = studentPresenter.StudentName,
                    StudentId = studentPresenter.StudentIdValue,
                    Grades = studentPresenter.GradesData
                };

                _students.Add(newStudent);
                SaveStudentsToStorage(_students);
                LoadStudents();

                MessageBox.Show("Student added successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void View_EditStudent(object sender, EventArgs e)
        {
            int selectedIndex = _view.GetSelectedRowIndex();
            if (selectedIndex < 0 || selectedIndex >= _students.Count)
                return;

            var selectedStudent = _students[selectedIndex];

            var studentForm = new StudentEditorForm();
            var studentPresenter = new StudentEditorPresenter(studentForm, selectedStudent);

            if (studentForm.ShowDialog() == DialogResult.OK)
            {
                selectedStudent.Name = studentPresenter.StudentName;
                selectedStudent.StudentId = studentPresenter.StudentIdValue;
                selectedStudent.Grades = studentPresenter.GradesData;

                SaveStudentsToStorage(_students);
                LoadStudents();
                _view.SelectRow(selectedIndex);

                MessageBox.Show("Student updated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void View_DeleteStudent(object sender, EventArgs e)
        {
            int selectedIndex = _view.GetSelectedRowIndex();
            if (selectedIndex < 0 || selectedIndex >= _students.Count)
                return;

            _students.RemoveAt(selectedIndex);
            SaveStudentsToStorage(_students);
            LoadStudents();

            MessageBox.Show("Student deleted successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void View_ComputeGpaForRow(object sender, EventArgs e)
        {
            int selectedIndex = _view.GetSelectedRowIndex();
            if (selectedIndex < 0 || selectedIndex >= _students.Count)
                return;

            var selectedStudent = _students[selectedIndex];

            var reportForm = new GpaReportForm();
            var gpaPresenter = new GpaReportPresenter(reportForm, selectedStudent);
            reportForm.ShowDialog();
        }

        private void View_RefreshData(object sender, EventArgs e)
        {
            LoadStudents();
        }

        // Storage helpers (temporary - using JSON or config file)
        private List<StudentData> GetStudentsFromStorage()
        {
            // TODO: Implement actual storage (database, file, etc.)
            return new List<StudentData>();
        }

        private void SaveStudentsToStorage(List<StudentData> students)
        {
            // TODO: Implement actual storage (database, file, etc.)
        }
    }

    // Data classes
    public class StudentData
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string StudentId { get; set; }
        public List<GradeData> Grades { get; set; } = new List<GradeData>();
    }

    public class GradeData
    {
        public string CourseName { get; set; }
        public int Credits { get; set; }
        public int Marks { get; set; }
    }
}
