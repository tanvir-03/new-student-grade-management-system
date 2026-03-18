using Application.Core.Models;
using Application.Core.Repositories;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;

namespace Infrastructure.Data.Repositories
{
    public class StudentRepository : IStudentRepository
    {
        private readonly string _connectionString;

        public StudentRepository(IDatabaseConfiguration configuration)
        {
            if (configuration == null)
                throw new ArgumentNullException(nameof(configuration));

            _connectionString = configuration.GetConnectionString();
        }

        public List<Student> GetAllStudents()
        {
            var students = new List<Student>();

            const string query = @"
                SELECT s.StudentId, s.StudentName, s.StudentIDNumber, 
                       c.CourseId, c.CourseName, c.Credits, c.Marks
                FROM Students s
                LEFT JOIN StudentCourses c ON s.StudentId = c.StudentId
                ORDER BY s.StudentId";

            try
            {
                using (var connection = new MySqlConnection(_connectionString))
                {
                    connection.Open();
                    using (var command = new MySqlCommand(query, connection))
                    {
                        using (var reader = command.ExecuteReader())
                        {
                            Student currentStudent = null;

                            while (reader.Read())
                            {
                                int studentId = reader.GetInt32(0);

                                // Check if this is a new student
                                if (currentStudent == null || currentStudent.Id != studentId)
                                {
                                    if (currentStudent != null)
                                        students.Add(currentStudent);

                                    currentStudent = new Student
                                    {
                                        Id = studentId,
                                        Name = reader.GetString(1),
                                        StudentId = reader.GetString(2),
                                        Grades = new List<CourseGrade>()
                                    };
                                }

                                // Add course grade if it exists
                                if (!reader.IsDBNull(4))
                                {
                                    var grade = new CourseGrade
                                    {
                                        CourseName = reader.GetString(4),
                                        Credits = reader.GetInt32(5),
                                        Marks = reader.GetInt32(6)
                                    };
                                    currentStudent.Grades.Add(grade);
                                }
                            }

                            if (currentStudent != null)
                                students.Add(currentStudent);
                        }
                    }
                }
            }
            catch (MySqlException ex)
            {
                throw new InvalidOperationException(
                    "An error occurred while retrieving students from the database.", ex);
            }

            return students;
        }

        public Student GetStudentById(int id)
        {
            const string query = @"
                SELECT s.StudentId, s.StudentName, s.StudentIDNumber, 
                       c.CourseName, c.Credits, c.Marks
                FROM Students s
                LEFT JOIN StudentCourses c ON s.StudentId = c.StudentId
                WHERE s.StudentId = @StudentId
                ORDER BY s.StudentId";

            try
            {
                using (var connection = new MySqlConnection(_connectionString))
                {
                    connection.Open();
                    using (var command = new MySqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@StudentId", id);

                        using (var reader = command.ExecuteReader())
                        {
                            Student student = null;

                            while (reader.Read())
                            {
                                if (student == null)
                                {
                                    student = new Student
                                    {
                                        Id = reader.GetInt32(0),
                                        Name = reader.GetString(1),
                                        StudentId = reader.GetString(2),
                                        Grades = new List<CourseGrade>()
                                    };
                                }

                                if (!reader.IsDBNull(3))
                                {
                                    var grade = new CourseGrade
                                    {
                                        CourseName = reader.GetString(3),
                                        Credits = reader.GetInt32(4),
                                        Marks = reader.GetInt32(5)
                                    };
                                    student.Grades.Add(grade);
                                }
                            }

                            return student;
                        }
                    }
                }
            }
            catch (MySqlException ex)
            {
                throw new InvalidOperationException(
                    $"An error occurred while retrieving student {id} from the database.", ex);
            }
        }

        public int AddStudent(Student student)
        {
            if (student == null)
                throw new ArgumentNullException(nameof(student));

            const string insertStudentQuery = @"
                INSERT INTO Students (StudentName, StudentIDNumber) 
                VALUES (@Name, @StudentId);
                SELECT LAST_INSERT_ID();";

            const string insertCourseQuery = @"
                INSERT INTO StudentCourses (StudentId, CourseName, Credits, Marks) 
                VALUES (@StudentId, @CourseName, @Credits, @Marks)";

            try
            {
                using (var connection = new MySqlConnection(_connectionString))
                {
                    connection.Open();

                    // Insert student and get the generated ID
                    int newStudentId;
                    using (var command = new MySqlCommand(insertStudentQuery, connection))
                    {
                        command.Parameters.AddWithValue("@Name", student.Name ?? string.Empty);
                        command.Parameters.AddWithValue("@StudentId", student.StudentId ?? string.Empty);
                        newStudentId = Convert.ToInt32(command.ExecuteScalar());
                    }

                    // Insert courses/grades
                    if (student.Grades != null && student.Grades.Count > 0)
                    {
                        using (var command = new MySqlCommand(insertCourseQuery, connection))
                        {
                            foreach (var grade in student.Grades)
                            {
                                command.Parameters.Clear();
                                command.Parameters.AddWithValue("@StudentId", newStudentId);
                                command.Parameters.AddWithValue("@CourseName", grade.CourseName ?? string.Empty);
                                command.Parameters.AddWithValue("@Credits", grade.Credits);
                                command.Parameters.AddWithValue("@Marks", grade.Marks);
                                command.ExecuteNonQuery();
                            }
                        }
                    }

                    return newStudentId;
                }
            }
            catch (MySqlException ex)
            {
                throw new InvalidOperationException(
                    "An error occurred while adding the student to the database.", ex);
            }
        }

        public bool UpdateStudent(Student student)
        {
            if (student == null)
                throw new ArgumentNullException(nameof(student));

            const string updateStudentQuery = @"
                UPDATE Students 
                SET StudentName = @Name, StudentIDNumber = @StudentId 
                WHERE StudentId = @Id";

            const string deleteCoursesQuery = @"
                DELETE FROM StudentCourses WHERE StudentId = @StudentId";

            const string insertCourseQuery = @"
                INSERT INTO StudentCourses (StudentId, CourseName, Credits, Marks) 
                VALUES (@StudentId, @CourseName, @Credits, @Marks)";

            try
            {
                using (var connection = new MySqlConnection(_connectionString))
                {
                    connection.Open();

                    // Update student basic info
                    using (var command = new MySqlCommand(updateStudentQuery, connection))
                    {
                        command.Parameters.AddWithValue("@Name", student.Name ?? string.Empty);
                        command.Parameters.AddWithValue("@StudentId", student.StudentId ?? string.Empty);
                        command.Parameters.AddWithValue("@Id", student.Id);
                        command.ExecuteNonQuery();
                    }

                    // Delete old courses/grades
                    using (var command = new MySqlCommand(deleteCoursesQuery, connection))
                    {
                        command.Parameters.AddWithValue("@StudentId", student.Id);
                        command.ExecuteNonQuery();
                    }

                    // Insert new courses/grades
                    if (student.Grades != null && student.Grades.Count > 0)
                    {
                        using (var command = new MySqlCommand(insertCourseQuery, connection))
                        {
                            foreach (var grade in student.Grades)
                            {
                                command.Parameters.Clear();
                                command.Parameters.AddWithValue("@StudentId", student.Id);
                                command.Parameters.AddWithValue("@CourseName", grade.CourseName ?? string.Empty);
                                command.Parameters.AddWithValue("@Credits", grade.Credits);
                                command.Parameters.AddWithValue("@Marks", grade.Marks);
                                command.ExecuteNonQuery();
                            }
                        }
                    }

                    return true;
                }
            }
            catch (MySqlException ex)
            {
                throw new InvalidOperationException(
                    $"An error occurred while updating student {student.Id} in the database.", ex);
            }
        }

        public bool DeleteStudent(int id)
        {
            const string deleteCoursesQuery = @"
                DELETE FROM StudentCourses WHERE StudentId = @StudentId";

            const string deleteStudentQuery = @"
                DELETE FROM Students WHERE StudentId = @StudentId";

            try
            {
                using (var connection = new MySqlConnection(_connectionString))
                {
                    connection.Open();

                    // Delete associated courses first
                    using (var command = new MySqlCommand(deleteCoursesQuery, connection))
                    {
                        command.Parameters.AddWithValue("@StudentId", id);
                        command.ExecuteNonQuery();
                    }

                    // Delete student
                    using (var command = new MySqlCommand(deleteStudentQuery, connection))
                    {
                        command.Parameters.AddWithValue("@StudentId", id);
                        int rowsAffected = command.ExecuteNonQuery();
                        return rowsAffected > 0;
                    }
                }
            }
            catch (MySqlException ex)
            {
                throw new InvalidOperationException(
                    $"An error occurred while deleting student {id} from the database.", ex);
            }
        }

        public int GetNextStudentId()
        {
            const string query = @"
                SELECT COALESCE(MAX(StudentId), 0) + 1 FROM Students";

            try
            {
                using (var connection = new MySqlConnection(_connectionString))
                {
                    connection.Open();
                    using (var command = new MySqlCommand(query, connection))
                    {
                        return Convert.ToInt32(command.ExecuteScalar());
                    }
                }
            }
            catch (MySqlException ex)
            {
                throw new InvalidOperationException(
                    "An error occurred while retrieving the next student ID.", ex);
            }
        }

        public bool StudentExists(int id)
        {
            const string query = @"
                SELECT COUNT(*) FROM Students WHERE StudentId = @StudentId";

            try
            {
                using (var connection = new MySqlConnection(_connectionString))
                {
                    connection.Open();
                    using (var command = new MySqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@StudentId", id);
                        int count = Convert.ToInt32(command.ExecuteScalar());
                        return count > 0;
                    }
                }
            }
            catch (MySqlException ex)
            {
                throw new InvalidOperationException(
                    $"An error occurred while checking if student {id} exists.", ex);
            }
        }

        public int GetStudentCount()
        {
            const string query = @"
                SELECT COUNT(*) FROM Students";

            try
            {
                using (var connection = new MySqlConnection(_connectionString))
                {
                    connection.Open();
                    using (var command = new MySqlCommand(query, connection))
                    {
                        return Convert.ToInt32(command.ExecuteScalar());
                    }
                }
            }
            catch (MySqlException ex)
            {
                throw new InvalidOperationException(
                    "An error occurred while retrieving the student count.", ex);
            }
        }
    }
}
