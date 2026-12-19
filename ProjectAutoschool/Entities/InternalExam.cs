using ProjectAutoschool.Entities.Enums;
using System.ComponentModel;

namespace ProjectAutoschool.Entities
{
    public class InternalExam
    {
        [DisplayName("Номер экзамена")]
        public int Id { get; init; }
        [DisplayName("Номер курсанта")]
        public int StudentId { get; private set; }

        [DisplayName("Тип экзамена")]
        public ExamType ExamType { get; private set; }

        [DisplayName("Дата экзамена")]
        public DateTime ExamDate { get; private set; }

        [DisplayName("Оценка")]
        public int Grade { get; private set; }

        [DisplayName("Курсант")]
        public string StudentFullName { get; private set; } = string.Empty;

        public static InternalExam CreateEntity(int id, int studentId,
                                                    ExamType examType, DateTime examDate,
                                                    int grade)
        {
            return new InternalExam
            {
                Id = id,
                StudentId = studentId,
                ExamType = examType,
                ExamDate = examDate,
                Grade = grade
            };
        }

        public void SetStudentFullName(string fullName)
        {
            StudentFullName = fullName ?? string.Empty;
        }
    }
}