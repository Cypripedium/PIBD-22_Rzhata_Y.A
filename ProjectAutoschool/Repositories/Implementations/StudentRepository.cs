using ProjectAutoschool.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace ProjectAutoschool.Repositories.Implementations
{
    internal class StudentRepository : IStudentRepository
    {
        public void CreateStudent(Student student) { }
        public void DeleteStudent(int id) { }
        public Student ReadStudentById(int id) =>
            Student.CreateEntity(0, string.Empty, string.Empty, string.Empty, 0);
        public IEnumerable<Student> ReadStudents() => [];
        public void UpdateStudent(Student student) { }
        public void UpdateStudentDebt(int studentId, decimal newDebt)
        { }
    }
}
