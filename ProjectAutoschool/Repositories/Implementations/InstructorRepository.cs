using Dapper;
using ProjectAutoschool.Entities;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using Npgsql;
using System;
using System.Collections.Generic;

namespace ProjectAutoschool.Repositories.Implementations
{
    internal class InstructorRepository : IInstructorRepository
    {
        private readonly IConnectionString _connectionString;
        private readonly ILogger<InstructorRepository> _logger;

        public InstructorRepository(IConnectionString connectionString,
                                    ILogger<InstructorRepository> logger)
        {
            _connectionString = connectionString ??
                throw new ArgumentNullException(nameof(connectionString));
            _logger = logger ??
                throw new ArgumentNullException(nameof(logger));
        }

        public void CreateInstructor(Instructor instructor)
        {
            _logger.LogInformation("Добавление инструктора");
            _logger.LogDebug("Объект: {json}", JsonConvert.SerializeObject(instructor));

            try
            {
                using var connection = new NpgsqlConnection(_connectionString.ConnectionString);
                var queryInsert = @"
                    INSERT INTO Instructors (FirstName, LastName, Category, CarModel)
                    VALUES (@FirstName, @LastName, @Category, @CarModel)";
                connection.Execute(queryInsert, instructor);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка при добавлении инструктора");
                throw;
            }
        }

        public void UpdateInstructor(Instructor instructor)
        {
            _logger.LogInformation("Редактирование инструктора");
            _logger.LogDebug("Объект: {json}", JsonConvert.SerializeObject(instructor));

            try
            {
                using var connection = new NpgsqlConnection(_connectionString.ConnectionString);
                var queryUpdate = @"
                    UPDATE Instructors
                    SET FirstName = @FirstName,
                        LastName = @LastName,
                        Category = @Category,
                        CarModel = @CarModel
                    WHERE Id = @Id";
                connection.Execute(queryUpdate, instructor);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка при редактировании инструктора");
                throw;
            }
        }

        public void DeleteInstructor(int id)
        {
            _logger.LogInformation("Удаление инструктора");
            _logger.LogDebug("Объект: {id}", id);

            try
            {
                using var connection = new NpgsqlConnection(_connectionString.ConnectionString);
                var queryDelete = "DELETE FROM Instructors WHERE Id = @id";
                connection.Execute(queryDelete, new { id });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка при удалении инструктора");
                throw;
            }
        }

        public Instructor ReadInstructorById(int id)
        {
            _logger.LogInformation("Получение инструктора по идентификатору");
            _logger.LogDebug("Объект: {id}", id);

            try
            {
                using var connection = new NpgsqlConnection(_connectionString.ConnectionString);
                var querySelect = "SELECT * FROM Instructors WHERE Id = @id";
                var instructor = connection.QueryFirst<Instructor>(querySelect, new { id });
                _logger.LogDebug("Найденный объект: {json}", JsonConvert.SerializeObject(instructor));
                return instructor;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка при поиске инструктора");
                throw;
            }
        }

        public IEnumerable<Instructor> ReadInstructors()
        {
            _logger.LogInformation("Получение всех инструкторов");

            try
            {
                using var connection = new NpgsqlConnection(_connectionString.ConnectionString);

                // ✅ Добавляем CONCAT для заполнения FullName
                var querySelect = @"
            SELECT Id, FirstName, LastName, Category, CarModel,
                   CONCAT(LastName, ' ', FirstName) AS FullName
            FROM Instructors
            ORDER BY LastName, FirstName";

                var instructors = connection.Query<Instructor>(querySelect).ToList();
                _logger.LogDebug("Полученные объекты: {json}", JsonConvert.SerializeObject(instructors));
                return instructors;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка при чтении инструкторов");
                throw;
            }
        }
    }
}