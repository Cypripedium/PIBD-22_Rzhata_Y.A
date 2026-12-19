using ProjectAutoschool.Entities.Enums;
using System.ComponentModel;

namespace ProjectAutoschool.Entities
{
    public class StudyGroup
    {
        public int Id { get; init; }

        [DisplayName("Название")]
        public string Name { get; private set; } = string.Empty;

        [DisplayName("Категория")]
        public CategoryType Category { get; private set; }

        [DisplayName("Дата начала")]
        public DateTime StartDate { get; private set; }

        [Browsable(false)]
        public int InstructorId { get; private set; }

        // ✅ Добавьте это свойство (Dapper запишет сюда результат JOIN)
        [DisplayName("Инструктор")]
        public string InstructorFullName { get; set; } = string.Empty;

        public static StudyGroup CreateEntity(int id, string name,
                                              CategoryType category, DateTime startDate,
                                              int instructorId)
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