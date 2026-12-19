using ProjectAutoschool.Entities;

public interface IStudentRepository
{
    IEnumerable<Student> ReadStudents();
    Student ReadStudentById(int id);
    void CreateStudent(Student student);
    void UpdateStudent(Student student);
    void DeleteStudent(int id);
    void UpdateStudentDebt(int studentId, decimal newDebt);  // ← добавить
}