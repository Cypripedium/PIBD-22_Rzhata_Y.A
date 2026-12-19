using ProjectAutoschool.Entities.Enums;
using System.ComponentModel;

namespace ProjectAutoschool.Entities
{
    public class Instructor
    {
        public int Id { get; init; }

        [DisplayName("Имя")]
        public string FirstName { get; private set; } = string.Empty;

        [DisplayName("Фамилия")]
        public string LastName { get; private set; } = string.Empty;

        [DisplayName("Категория")]
        public CategoryType Category { get; private set; }

        [DisplayName("Марка авто")]
        public string CarModel { get; private set; } = string.Empty;

        [DisplayName("Инструктор")]
        public string FullName { get; set; } = string.Empty;

        public static Instructor CreateEntity(int id, string firstName, string lastName,
                                              CategoryType category, string carModel)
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
    }
}