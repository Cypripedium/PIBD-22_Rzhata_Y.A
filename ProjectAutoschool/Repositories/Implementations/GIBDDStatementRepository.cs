using Dapper;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using Npgsql;
using ProjectAutoschool.Entities;

namespace ProjectAutoschool.Repositories.Implementations
{
    internal class GIBDDStatementRepository : IGIBDDStatementRepository
    {
        private readonly IConnectionString _connectionString;
        private readonly ILogger<GIBDDStatementRepository> _logger;

        public GIBDDStatementRepository(IConnectionString connectionString,
                                        ILogger<GIBDDStatementRepository> logger)
        {
            _connectionString = connectionString ??
                throw new ArgumentNullException(nameof(connectionString));
            _logger = logger ??
                throw new ArgumentNullException(nameof(logger));
        }

        public void CreateGIBDDStatement(GIBDDStatement statement)
        {
            _logger.LogInformation("Добавление ведомости ГИБДД");
            _logger.LogDebug("Объект: {json}", JsonConvert.SerializeObject(statement));

            try//вот она, транзакция
            {
                using var connection = new NpgsqlConnection(_connectionString.ConnectionString);
                connection.Open();

                using var transaction = connection.BeginTransaction();

                try
                {
                    var queryInsertStatement = @"
                        INSERT INTO GIBDDStatements (InstructorId, ExamDate)
                        VALUES (@InstructorId, @ExamDate)
                        RETURNING Id";
                    var statementId = connection.QueryFirst<int>(
                        queryInsertStatement,
                        new { statement.InstructorId, statement.ExamDate },
                        transaction);

                    _logger.LogDebug("Создана ведомость с Id = {id}", statementId);

                    var queryInsertStudent = @"
                        INSERT INTO GIBDDStatementStudents (StatementId, StudentId, TheoryGrade, DrivingGrade)
                        VALUES (@StatementId, @StudentId, @TheoryGrade, @DrivingGrade)";

                    foreach (var student in statement.Students)
                    {
                        connection.Execute(queryInsertStudent,
                            new
                            {
                                StatementId = statementId,
                                student.StudentId,
                                student.TheoryGrade,
                                student.DrivingGrade
                            },
                            transaction);
                    }

                    transaction.Commit();
                    _logger.LogInformation("Ведомость ГИБДД успешно сохранена");
                }
                catch
                {
                    transaction.Rollback();
                    _logger.LogError("Ошибка при сохранении ведомости, транзакция откатана");
                    throw;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка при добавлении ведомости ГИБДД");
                throw;
            }
        }

        public void DeleteGIBDDStatement(int id)
        {
            _logger.LogInformation("Удаление ведомости ГИБДД");
            _logger.LogDebug("Объект: {id}", id);

            try
            {
                using var connection = new NpgsqlConnection(_connectionString.ConnectionString);
                var queryDelete = "DELETE FROM GIBDDStatements WHERE Id = @id";
                connection.Execute(queryDelete, new { id });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка при удалении ведомости ГИБДД");
                throw;
            }
        }

        public IEnumerable<GIBDDStatement> ReadGIBDDStatements()
        {
            _logger.LogInformation("Получение всех ведомостей ГИБДД");

            try
            {
                using var connection = new NpgsqlConnection(_connectionString.ConnectionString);

                var queryStatements = @"
            SELECT g.Id, g.InstructorId, g.ExamDate,
                   CONCAT(i.LastName, ' ', i.FirstName) AS InstructorFullName
            FROM GIBDDStatements g
            JOIN Instructors i ON g.InstructorId = i.Id
            ORDER BY g.ExamDate DESC";
                var statements = connection.Query<GIBDDStatement>(queryStatements).ToList();

                foreach (var statement in statements)
                {
                    var queryStudents = @"
                SELECT gss.Id, gss.StudentId, gss.TheoryGrade, gss.DrivingGrade,
                       CONCAT(s.LastName, ' ', s.FirstName) AS StudentFullName
                FROM GIBDDStatementStudents gss
                JOIN Students s ON gss.StudentId = s.Id
                WHERE gss.StatementId = @StatementId";
                    var students = connection.Query<GIBDDStatementStudent>(
                        queryStudents, new { StatementId = statement.Id }).ToList();

                    statement.Students = students;
                }

                return statements;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка при чтении ведомостей ГИБДД");
                throw;
            }
        }
    }
}