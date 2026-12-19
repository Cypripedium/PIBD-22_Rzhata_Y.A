namespace ProjectAutoschool.Entities
{
    public class GIBDDStatementStudent
    {
        public int Id { get; init; }
        public int StudentId { get; private set; }
        public int TheoryGrade { get; private set; }
        public int DrivingGrade { get; private set; }

        public static GIBDDStatementStudent CreateElement(int id, int studentId,
                                                           int theoryGrade, int drivingGrade)
        {
            return new GIBDDStatementStudent
            {
                Id = id,
                StudentId = studentId,
                TheoryGrade = theoryGrade,
                DrivingGrade = drivingGrade
            };
        }
    }
}