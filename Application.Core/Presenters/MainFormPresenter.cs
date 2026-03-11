using Application.Core.Models;
using Application.Core.Services;
using Application.Core.Views;
using System;
using System.Linq;

namespace Application.Core.Presenters
{
    public class MainFormPresenter : IPresenter
    {
        private readonly IMainFormView _view;
        private readonly IStudentService _studentService;
        private readonly IGpaService _gpaService;

        // Events for UI layer to handle form operations
        public event EventHandler<StudentEditorEventArgs> ShowAddStudentForm;
        public event EventHandler<StudentEditorEventArgs> ShowEditStudentForm;
        public event EventHandler<StudentGpaEventArgs> ShowComputeGpaForm;

        public MainFormPresenter(IMainFormView view, IStudentService studentService, IGpaService gpaService)
        {
            _view = view ?? throw new ArgumentNullException(nameof(view));
            _studentService = studentService ?? throw new ArgumentNullException(nameof(studentService));
            _gpaService = gpaService ?? throw new ArgumentNullException(nameof(gpaService));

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
            var students = _studentService.GetAllStudents();

            _view.StudentsData = students.Select(s => new StudentRowViewData
            {
                Id = s.Id.ToString(),
                Name = s.Name,
                StudentId = s.StudentId,
                CourseCount = s.Grades.Count.ToString()
            }).ToList();
        }

        private void View_AddStudent(object sender, EventArgs e)
        {
            ShowAddStudentForm?.Invoke(this, new StudentEditorEventArgs(null));
        }

        private void View_EditStudent(object sender, EventArgs e)
        {
            int selectedIndex = _view.GetSelectedRowIndex();
            if (selectedIndex < 0)
                return;

            var studentData = _view.StudentsData[selectedIndex];
            if (!int.TryParse(studentData.Id, out int studentId))
                return;

            var student = _studentService.GetStudentById(studentId);
            if (student == null)
                return;

            ShowEditStudentForm?.Invoke(this, new StudentEditorEventArgs(student));
        }

        private void View_DeleteStudent(object sender, EventArgs e)
        {
            int selectedIndex = _view.GetSelectedRowIndex();
            if (selectedIndex < 0)
                return;

            var studentData = _view.StudentsData[selectedIndex];
            if (!int.TryParse(studentData.Id, out int studentId))
                return;

            if (_studentService.DeleteStudent(studentId))
            {
                LoadStudents();
            }
        }

        private void View_ComputeGpaForRow(object sender, EventArgs e)
        {
            int selectedIndex = _view.GetSelectedRowIndex();
            if (selectedIndex < 0)
                return;

            var studentData = _view.StudentsData[selectedIndex];
            if (!int.TryParse(studentData.Id, out int studentId))
                return;

            var student = _studentService.GetStudentById(studentId);
            if (student == null)
                return;

            ShowComputeGpaForm?.Invoke(this, new StudentGpaEventArgs(student));
        }

        private void View_RefreshData(object sender, EventArgs e)
        {
            LoadStudents();
        }

        public void AddStudent(Student student)
        {
            if (student != null)
            {
                _studentService.AddStudent(student);
                LoadStudents();
            }
        }

        public void UpdateStudent(Student student)
        {
            if (student != null)
            {
                _studentService.UpdateStudent(student);
                LoadStudents();
            }
        }

        public Student GetStudent(int id)
        {
            return _studentService.GetStudentById(id);
        }
    }

    public class StudentEditorEventArgs : EventArgs
    {
        public Student Student { get; }

        public StudentEditorEventArgs(Student student)
        {
            Student = student;
        }
    }

    public class StudentGpaEventArgs : EventArgs
    {
        public Student Student { get; }

        public StudentGpaEventArgs(Student student)
        {
            Student = student;
        }
    }
}
