using Microsoft.Extensions.Logging;
using ProjectAutoschool.Repositories;

namespace ProjectAutoschool.Reports
{
    internal class DirectoryReport
    {
        private readonly IStudentRepository _studentRepository;
        private readonly IStudyGroupRepository _studyGroupRepository;
        private readonly IInstructorRepository _instructorRepository;
        private readonly ILogger<DirectoryReport> _logger;

        public DirectoryReport(IStudentRepository studentRepository,
                               IStudyGroupRepository studyGroupRepository,
                               IInstructorRepository instructorRepository,
                               ILogger<DirectoryReport> logger)
        {
            _studentRepository = studentRepository ??
                throw new ArgumentNullException(nameof(studentRepository));
            _studyGroupRepository = studyGroupRepository ??
                throw new ArgumentNullException(nameof(studyGroupRepository));
            _instructorRepository = instructorRepository ??
                throw new ArgumentNullException(nameof(instructorRepository));
            _logger = logger ??
                throw new ArgumentNullException(nameof(logger));
        }

        public bool CreateDoc(string filePath, bool includeStudents,
                              bool includeStudyGroups, bool includeInstructors)
        {
            _logger.LogInformation("\n\n");
            _logger.LogInformation("ДОК. ОТЧЕТ ПО СПРАВОЧНИКАМ НАЧАЛИ СОЗДАВАТЬ");
            _logger.LogInformation("Время начала: {startTime}", DateTime.Now.ToString("dd.MM.yyyy HH:mm:ss"));
            _logger.LogInformation("Путь к файлу: {filePath}", filePath);
            _logger.LogInformation("Параметры отчета: Курсанты={students}, Группы={groups}, Инструкторы={instructors}",
                includeStudents, includeStudyGroups, includeInstructors);
            try
            {
                var builder = new WordBuilder(filePath)
                    .AddHeader("Справочники автошколы");

                if (includeStudents)
                {
                    builder.AddParagraph("Курсанты")
                           .AddTable([2400, 2400, 2400, 2400, 2400], GetStudents());
                }

                if (includeStudyGroups)
                {
                    builder.AddParagraph("Учебные группы")
                           .AddTable([2400, 2400, 2400, 2400], GetStudyGroups());
                }

                if (includeInstructors)
                {
                    builder.AddParagraph("Инструкторы")
                           .AddTable([2400, 2400, 2400, 2400], GetInstructors());
                }

                builder.Build();
                _logger.LogInformation("ДОК. ОТЧЕТ ПО СПРАВОЧНИКАМ СОЗДАЛИ - THE END LOG");
                _logger.LogInformation("\n\n");
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка при формировании документа");
                return false;
            }
        }

        private List<string[]> GetStudents()
        {
            return new List<string[]>
            {
                new[] { "Имя", "Фамилия", "Телефон", "Стоимость", "Долг" }
            }
            .Union(
                _studentRepository.ReadStudents()
                    .Select(x => new[]
                    {
                        x.FirstName,
                        x.LastName,
                        x.Phone,
                        x.TotalCost.ToString("N2"),
                        x.Debt.ToString("N2")
                    })
            ).ToList();
        }

        private List<string[]> GetStudyGroups()
        {
            return new List<string[]>
            {
                new[] { "Название", "Категория", "Дата начала", "Инструктор" }
            }
            .Union(
                _studyGroupRepository.ReadStudyGroups()
                    .Select(x => new[]
                    {
                        x.Name,
                        x.Category.ToString(),
                        x.StartDate.ToString("dd.MM.yyyy"),
                        x.InstructorFullName
                    })
            ).ToList();
        }

        private List<string[]> GetInstructors()
        {
            return new List<string[]>
            {
                new[] { "Имя", "Фамилия", "Категория", "Марка авто" }
            }
            .Union(
                _instructorRepository.ReadInstructors()
                    .Select(x => new[]
                    {
                        x.FirstName,
                        x.LastName,
                        x.Category.ToString(),
                        x.CarModel
                    })
            ).ToList();
        }
    }
}