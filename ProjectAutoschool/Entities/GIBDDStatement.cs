using System.Collections.Generic;
using System.ComponentModel;

namespace ProjectAutoschool.Entities
{
    public class GIBDDStatement
    {
        [Browsable(false)]
        public int Id { get; init; }

        [Browsable(false)]
        public int InstructorId { get; private set; }

        [DisplayName("Дата экзамена")]
        public DateTime ExamDate { get; private set; }

        [DisplayName("Инструктор")]
        public string InstructorFullName { get; set; } = string.Empty;

        [Browsable(false)]
        public IEnumerable<GIBDDStatementStudent> Students { get; set; }
            = new List<GIBDDStatementStudent>();

        public static GIBDDStatement CreateOperation(int id, int instructorId,
                                                      DateTime examDate,
                                                      IEnumerable<GIBDDStatementStudent> students)
        {
            return new GIBDDStatement
            {
                Id = id,
                InstructorId = instructorId,
                ExamDate = examDate,
                Students = students ?? new List<GIBDDStatementStudent>()
            };
        }
    }
}