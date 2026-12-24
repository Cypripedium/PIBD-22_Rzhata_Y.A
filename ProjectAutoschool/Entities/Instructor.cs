using ProjectAutoschool.Entities.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace ProjectAutoschool.Entities
{
    public class Instructor
    {
        public int Id { get; init; }
        public string FirstName { get; private set; } = string.Empty;
        public string LastName { get; private set; } = string.Empty;
        public CategoryType Category { get; private set; }
        public string CarModel { get; private set; } = string.Empty;

        public static Instructor CreateEntity(int id, string firstName, string lastName,
                                              CategoryType category, string carModel, int InstructorId)
        {
            return new Instructor
            {
                Id = id,
                FirstName = firstName ?? string.Empty,
                LastName = lastName ?? string.Empty,
                Category = category,
                CarModel = carModel ?? string.Empty
            };
        }

        internal static Instructor CreateEntity(int v, string empty1, string empty2, CategoryType none, string empty3)
        {
            throw new NotImplementedException();
        }
    }
}
