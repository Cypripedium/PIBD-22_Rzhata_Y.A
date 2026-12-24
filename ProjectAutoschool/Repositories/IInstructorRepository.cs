using ProjectAutoschool.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace ProjectAutoschool.Repositories
{
    public interface IInstructorRepository
    {
        IEnumerable<Instructor> ReadInstructors();
        Instructor ReadInstructorById(int id);
        void CreateInstructor(Instructor instructor);
        void UpdateInstructor(Instructor instructor);
        void DeleteInstructor(int id);
    }
}
