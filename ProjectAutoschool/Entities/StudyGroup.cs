using ProjectAutoschool.Entities.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace ProjectAutoschool.Entities
{
    public class StudyGroup
    {
        public int Id { get; init; }
        public string Name { get; private set; } = string.Empty;
        public CategoryType Category { get; private set; }
        public DateTime StartDate { get; private set; }
        public int InstructorId { get; private set; }

        public static StudyGroup CreateEntity(int id, string name,
                                              CategoryType category, DateTime startDate, int instructorId)
        {
            return new StudyGroup
            {
                Id = id,
                Name = name ?? string.Empty,
                Category = category,
                StartDate = startDate,
                InstructorId = instructorId
            };
        }

    }
}
