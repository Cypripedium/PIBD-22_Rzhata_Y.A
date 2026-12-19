using Dapper;
using ProjectAutoschool.Entities;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using Npgsql;
using System;
using System.Collections.Generic;

namespace ProjectAutoschool.Repositories.Implementations
{
    internal class InternalExamRepository : IInternalExamRepository
    {
        private readonly IConnectionString _connectionString;
        private readonly ILogger<InternalExamRepository> _logger;

        public InternalExamRepository(IConnectionString connectionString,
                                      ILogger<InternalExamRepository> logger)
        {
            _connectionString = connectionString ??
                throw new ArgumentNullException(nameof(connectionString));
            _logger = logger ??
                throw new ArgumentNullException(nameof(logger));
        }

        public void CreateInternalExam(InternalExam internalExam)
        {
            _logger.LogInformation("Добавление внутреннего экзамена");
            _logger.LogDebug("Объект: {json}", JsonConvert.SerializeObject(internalExam));

            try
            {
                using var connection = new NpgsqlConnection(_connectionString.ConnectionString);
                var queryInsert = @"
                    INSERT INTO InternalExams (StudentId, ExamType, ExamDate, Grade)
                    VALUES (@StudentId, @ExamType, @ExamDate, @Grade)";
                connection.Execute(queryInsert, internalExam);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка при добавлении внутреннего экзамена");
                throw;
            }
        }

        public void DeleteInternalExam(int id)
        {
            _logger.LogInformation("Удаление внутреннего экзамена");
            _logger.LogDebug("Объект: {id}", id);

            try
            {
                using var connection = new NpgsqlConnection(_connectionString.ConnectionString);
                var queryDelete = "DELETE FROM InternalExams WHERE Id = @id";
                connection.Execute(queryDelete, new { id });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка при удалении внутреннего экзамена");
                throw;
            }
        }

        public IEnumerable<InternalExam> ReadInternalExams()
        {
            _logger.LogInformation("Получение всех внутренних экзаменов");

            try
            {
                using var connection = new NpgsqlConnection(_connectionString.ConnectionString);
                var querySelect = @"
                    SELECT e.Id, e.StudentId, e.ExamType, e.ExamDate, e.Grade,
                           CONCAT(s.LastName, ' ', s.FirstName) AS StudentFullName
                    FROM InternalExams e
                    JOIN Students s ON e.StudentId = s.Id
                    ORDER BY e.ExamDate DESC";
                var exams = connection.Query<InternalExam>(querySelect);
                _logger.LogDebug("Полученные объекты: {json}", JsonConvert.SerializeObject(exams));
                return exams;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка при чтении внутренних экзаменов");
                throw;
            }
        }
        public (int? TheoryGrade, int? DrivingGrade) GetLastExamGrades(int studentId)
        {
            _logger.LogInformation("Получение последних оценок внутреннего экзамена курсанта");
            _logger.LogDebug("StudentId: {id}", studentId);

            try
            {
                using var connection = new NpgsqlConnection(_connectionString.ConnectionString);

                // Получаем последнюю оценку по теории
                var queryTheory = @"
            SELECT Grade 
            FROM InternalExams 
            WHERE StudentId = @studentId AND ExamType = 1
            ORDER BY ExamDate DESC 
            LIMIT 1";
                var theoryGrade = connection.QueryFirstOrDefault<int?>(queryTheory, new { studentId });

                // Получаем последнюю оценку по вождению
                var queryDriving = @"
            SELECT Grade 
            FROM InternalExams 
            WHERE StudentId = @studentId AND ExamType = 2
            ORDER BY ExamDate DESC 
            LIMIT 1";
                var drivingGrade = connection.QueryFirstOrDefault<int?>(queryDriving, new { studentId });

                _logger.LogDebug("TheoryGrade: {theory}, DrivingGrade: {driving}", theoryGrade, drivingGrade);

                return (theoryGrade, drivingGrade);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка при получении оценок внутреннего экзамена");
                throw;
            }
        }
    }
}