using Application.Core.Models;
using System.Collections.Generic;

namespace Application.Core.Services
{
    public interface IStudentService
    {
        IEnumerable<Student> GetAllStudents();

        int AddStudent(Student student);

        bool UpdateStudent(Student student);

        bool DeleteStudent(int id);

        Student GetStudentById(int id);
    }
}
