using Application.Core.Models;
using Application.Core.Views;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Application.Core.Presenters
{
    public class StudentEditorPresenter : IPresenter
    {
        private readonly IStudentEditorView _view;
        private Student _currentStudent;
        private bool _isNewStudent;

        // Constructor for NEW student
        public StudentEditorPresenter(IStudentEditorView view)
        {
            _view = view ?? throw new ArgumentNullException(nameof(view));
            _currentStudent = new Student();
            _isNewStudent = true;

            SubscribeToEvents();
            OnViewLoading();
        }

        // Constructor for EDITING existing student
        public StudentEditorPresenter(IStudentEditorView view, Student student)
        {
            _view = view ?? throw new ArgumentNullException(nameof(view));
            _currentStudent = student ?? throw new ArgumentNullException(nameof(student));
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

                var grades = _currentStudent.Grades?.Select(g => new GradeViewData
                {
                    CourseName = g.CourseName,
                    Credits = g.Credits,
                    Marks = (int)g.Marks
                }).ToList() ?? new List<GradeViewData>();

                _view.Grades = grades;
            }
            else
            {
                // Clear form for new student
                _view.ClearForm();
            }
        }

        private void View_SaveStudent(object sender, EventArgs e)
        {
            try
            {
                // Get validated data from view
                string name = _view.StudentName;
                string studentId = _view.StudentId;
                var grades = _view.Grades;

                // Update current student with form data
                _currentStudent.Name = name;
                _currentStudent.StudentId = studentId;
                _currentStudent.Grades = grades?.Select(g => new CourseGrade
                {
                    CourseName = g.CourseName,
                    Credits = g.Credits,
                    Marks = g.Marks
                }).ToList() ?? new List<CourseGrade>();

                // The UI layer is responsible for showing success message and closing the form
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error saving student: {ex.Message}");
                throw;
            }
        }

        private void View_CancelEdit(object sender, EventArgs e)
        {
            // The UI layer is responsible for closing the form
        }

        // Public properties for MainFormPresenter to access saved data
        public Student CurrentStudent => _currentStudent;
        public bool IsNewStudent => _isNewStudent;
    }
}
