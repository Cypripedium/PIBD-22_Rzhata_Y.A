using System;
using System.Collections.Generic;
using System.Text;
using ProjectAutoschool.Entities;
using ProjectAutoschool.Entities.Enums;

namespace ProjectAutoschool.Repositories.Implementations
{
    internal class InternalExamRepository : IInternalExamRepository
    {
        public void CreateInternalExam(InternalExam exam) { }

        public void DeleteInternalExam(int id)
        {
            throw new NotImplementedException();
        }

        public (int? TheoryGrade, int? DrivingGrade) GetLastExamGrades(int studentId)
        {
            throw new NotImplementedException();
        }

        public IEnumerable<InternalExam> ReadInternalExams() => new List<InternalExam>();
    }
}
