using Application.Core.Models;
using System.Collections.Generic;

namespace Application.Core.Repositories
{
    public interface IStudentRepository
    {
        List<Student> GetAllStudents();
        Student GetStudentById(int id);
        int AddStudent(Student student);
        bool UpdateStudent(Student student);
        bool DeleteStudent(int id);
        int GetNextStudentId();
        bool StudentExists(int id);
        int GetStudentCount();
    }
}
