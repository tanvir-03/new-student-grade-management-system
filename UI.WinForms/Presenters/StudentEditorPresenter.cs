using System;
using System.Collections.Generic;
using System.Windows.Forms;
using UI.WinForms.Forms;

namespace UI.WinForms.Presenters
{
    public class StudentEditorPresenter
    {
        private readonly StudentEditorForm _view;
        private StudentData _currentStudent;
        private bool _isNewStudent;

        // Constructor for NEW student
        public StudentEditorPresenter(StudentEditorForm view)
        {
            _view = view;
            _isNewStudent = true;

            SubscribeToEvents();
            OnViewLoading();
        }

        // Constructor for EDITING existing student
        public StudentEditorPresenter(StudentEditorForm view, StudentData student)
        {
            _view = view;
            _currentStudent = student;
            _isNewStudent = false;

            SubscribeToEvents();
            OnViewLoading();
        }

        private void SubscribeToEvents()
        {
            _view.SaveStudent += View_SaveStudent;
            _view.CancelEdit += View_CancelEdit;
        }

        public void OnViewLoading()
        {
            if (!_isNewStudent && _currentStudent != null)
            {
                // Load existing student data
                _view.StudentName = _currentStudent.Name;
                _view.StudentId = _currentStudent.StudentId;

                var grades = new List<GradeData>();
                foreach (var grade in _currentStudent.Grades)
                {
                    grades.Add(new GradeData
                    {
                        CourseName = grade.CourseName,
                        Credits = grade.Credits,
                        Marks = grade.Marks
                    });
                }
                // Convert to Form's GradeData
                var formGrades = ConvertToFormGrades(grades);
                _view.Grades = formGrades;
            }
            else
            {
                // Clear form for new student
                _view.ClearForm();
            }
        }

        private List<Forms.GradeData> ConvertToFormGrades(List<GradeData> grades)
        {
            var result = new List<Forms.GradeData>();
            foreach (var g in grades)
            {
                result.Add(new Forms.GradeData
                {
                    CourseName = g.CourseName,
                    Credits = g.Credits,
                    Marks = g.Marks
                });
            }
            return result;
        }

        private void View_SaveStudent(object sender, EventArgs e)
        {
            try
            {
                // Get validated data from view
                string name = _view.StudentName;
                string studentId = _view.StudentId;
                var grades = _view.Grades;

                // Store for retrieval by presenter
                if (_currentStudent == null)
                {
                    _currentStudent = new StudentData();
                }

                _currentStudent.Name = name;
                _currentStudent.StudentId = studentId;
                _currentStudent.Grades = new List<GradeData>();

                foreach (var grade in grades)
                {
                    _currentStudent.Grades.Add(new GradeData
                    {
                        CourseName = grade.CourseName,
                        Credits = grade.Credits,
                        Marks = grade.Marks
                    });
                }

                // Close form with OK result
                _view.DialogResult = DialogResult.OK;
                _view.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error saving student: {ex.Message}", "Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void View_CancelEdit(object sender, EventArgs e)
        {
            _view.DialogResult = DialogResult.Cancel;
            _view.Close();
        }

        // Public properties for MainFormPresenter to access saved data
        public string StudentName => _currentStudent?.Name ?? "";
        public string StudentIdValue => _currentStudent?.StudentId ?? "";
        public List<GradeData> GradesData => _currentStudent?.Grades ?? new List<GradeData>();
    }
}
