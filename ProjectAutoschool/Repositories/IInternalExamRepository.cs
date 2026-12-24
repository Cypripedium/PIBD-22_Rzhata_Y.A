using ProjectAutoschool.Entities;
using System.Collections.Generic;

using System.Collections.Generic;

namespace ProjectAutoschool.Repositories
{
    public interface IInternalExamRepository
    {
        IEnumerable<InternalExam> ReadInternalExams();
        void CreateInternalExam(InternalExam internalExam);
        void DeleteInternalExam(int id);
        (int? TheoryGrade, int? DrivingGrade) GetLastExamGrades(int studentId);
    }
}