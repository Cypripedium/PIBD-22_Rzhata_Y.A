using ProjectAutoschool.Entities;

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