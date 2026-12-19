using ProjectAutoschool.Operations;
using System.ComponentModel;

namespace ProjectAutoschool.Entities
{
    public class GIBDDStatement
    {
        
        public int Id { get; init; }

        
        public int InstructorId { get; private set; }

        [DisplayName("Дата экзамена")]
        public DateTime ExamDate { get; private set; }

        [DisplayName("Инструктор")]
        public string InstructorFullName { get; private set; } = string.Empty;

        [DisplayName("Курсанты")]
        public string StudentsInfo { get; private set; } = string.Empty;

        [Browsable(false)]
        public IEnumerable<GIBDDStatementStudent> Students { get; private set; } = [];

        public static GIBDDStatement CreateOperation(int id, int instructorId,
                                                      DateTime examDate,
                                                      IEnumerable<GIBDDStatementStudent> students)
        {
            return new GIBDDStatement
            {
                Id = id,
                InstructorId = instructorId,
                ExamDate = examDate,
                Students = students
            };
        }

        public void SetInstructorFullName(string fullName)
        {
            InstructorFullName = fullName ?? string.Empty;
        }

        public void SetStudentsInfo(string info)
        {
            StudentsInfo = info ?? string.Empty;
        }
    }
}