using Application.Core.Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Application.Core.Services
{
    public class StudentService : IStudentService
    {
        private readonly List<Student> _students = new List<Student>();
        private int _nextId = 1;

        public IEnumerable<Student> GetAllStudents()
        {
            return _students.AsEnumerable();
        }

        public Student GetStudentById(int id)
        {
            return _students.FirstOrDefault(s => s.Id == id);
        }

        public int AddStudent(Student student)
        {
            if (student == null)
                throw new ArgumentNullException(nameof(student));

            student.Id = _nextId++;
            _students.Add(student);
            return student.Id;
        }

        public bool UpdateStudent(Student student)
        {
            if (student == null)
                throw new ArgumentNullException(nameof(student));

            var existingStudent = GetStudentById(student.Id);
            if (existingStudent == null)
                return false;

            existingStudent.Name = student.Name;
            existingStudent.StudentId = student.StudentId;
            existingStudent.Grades = student.Grades ?? new List<CourseGrade>();

            return true;
        }

        public bool DeleteStudent(int id)
        {
            var student = GetStudentById(id);
            if (student == null)
                return false;

            _students.Remove(student);
            return true;
        }
    }
}
