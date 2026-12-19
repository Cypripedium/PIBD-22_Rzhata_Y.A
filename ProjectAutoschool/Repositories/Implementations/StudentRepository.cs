using Dapper;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using Npgsql;

namespace ProjectAutoschool.Repositories.Implementations
{
    internal class StudentRepository : IStudentRepository
    {
        private readonly IConnectionString _connectionString;
        private readonly ILogger<StudentRepository> _logger;

        public StudentRepository(IConnectionString connectionString,
                                 ILogger<StudentRepository> logger)
        {
            _connectionString = connectionString ??
                throw new ArgumentNullException(nameof(connectionString));
            _logger = logger ??
                throw new ArgumentNullException(nameof(logger));
        }

        public void CreateStudent(Student student)
        {
            _logger.LogInformation("Добавление курсанта");
            _logger.LogDebug("Объект: {json}", JsonConvert.SerializeObject(student));

            try
            {
                using var connection = new NpgsqlConnection(_connectionString.ConnectionString);

                var queryInsert = @"
            INSERT INTO Students (FirstName, LastName, Phone, TotalCost, Debt, GroupId)
            VALUES (@FirstName, @LastName, @Phone, @TotalCost, @Debt, @GroupId)";

                connection.Execute(queryInsert, student);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка при добавлении курсанта");
                throw;
            }
        }

        public void UpdateStudent(Student student)
        {
            _logger.LogInformation("Редактирование курсанта");
            _logger.LogDebug("Объект: {json}", JsonConvert.SerializeObject(student));

            try
            {
                using var connection = new NpgsqlConnection(_connectionString.ConnectionString);
                var queryUpdate = @"
                    UPDATE Students
                    SET FirstName = @FirstName,
                        LastName = @LastName,
                        Phone = @Phone,
                        TotalCost = @TotalCost,
                        GroupId = @GroupId
                    WHERE Id = @Id";
                connection.Execute(queryUpdate, student);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка при редактировании курсанта");
                throw;
            }
        }

        public void DeleteStudent(int id)
        {
            _logger.LogInformation("Удаление курсанта");
            _logger.LogDebug("Объект: {id}", id);

            try
            {
                using var connection = new NpgsqlConnection(_connectionString.ConnectionString);
                var queryDelete = "DELETE FROM Students WHERE Id = @id";
                connection.Execute(queryDelete, new { id });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка при удалении курсанта");
                throw;
            }
        }

        public Student ReadStudentById(int id)
        {
            _logger.LogInformation("Получение курсанта по идентификатору");
            _logger.LogDebug("Объект: {id}", id);

            try
            {
                using var connection = new NpgsqlConnection(_connectionString.ConnectionString);
                var querySelect = "SELECT * FROM Students WHERE Id = @id";
                var student = connection.QueryFirst<Student>(querySelect, new { id });
                _logger.LogDebug("Найденный объект: {json}", JsonConvert.SerializeObject(student));
                return student;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка при поиске курсанта");
                throw;
            }
        }

        public void UpdateStudentDebt(int studentId, decimal newDebt)
        {
            _logger.LogInformation("Обновление долга курсанта");
            _logger.LogDebug("StudentId: {id}, Новый долг: {debt}", studentId, newDebt);

            try
            {
                using var connection = new NpgsqlConnection(_connectionString.ConnectionString);
                var queryUpdate = "UPDATE Students SET Debt = @newDebt WHERE Id = @studentId";
                connection.Execute(queryUpdate, new { studentId, newDebt });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка при обновлении долга курсанта");
                throw;
            }
        }

        public IEnumerable<Student> ReadStudents()
        {
            _logger.LogInformation("Получение всех курсантов");

            try
            {
                using var connection = new NpgsqlConnection(_connectionString.ConnectionString);

                var querySelect = @"
            SELECT Id, FirstName, LastName, Phone, TotalCost, Debt, GroupId,
                   CONCAT(LastName, ' ', FirstName) AS FullName
            FROM Students
            ORDER BY LastName, FirstName";

                var students = connection.Query<Student>(querySelect).ToList();
                _logger.LogDebug("Полученные объекты: {json}", JsonConvert.SerializeObject(students));
                return students;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка при чтении курсантов");
                throw;
            }
        }
    }
}