using ProjectAutoschool.Entities;
using ProjectAutoschool.Entities.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace ProjectAutoschool.Repositories.Implementations
{
    internal class InstructorRepository : IInstructorRepository
    {
        public void CreateInstructor(Instructor instructor) { }
        public void DeleteInstructor(int id) { }
        public Instructor ReadInstructorById(int id) =>
            Instructor.CreateEntity(0, string.Empty, string.Empty, CategoryType.None, string.Empty);
        public IEnumerable<Instructor> ReadInstructors() => [];
        public void UpdateInstructor(Instructor instructor) { }
    }
}
