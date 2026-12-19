using Dapper;
using ProjectAutoschool.Entities;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using Npgsql;
using System;
using System.Collections.Generic;

namespace ProjectAutoschool.Repositories.Implementations
{
    internal class StudyGroupRepository : IStudyGroupRepository
    {
        private readonly IConnectionString _connectionString;
        private readonly ILogger<StudyGroupRepository> _logger;

        public StudyGroupRepository(IConnectionString connectionString,
                                    ILogger<StudyGroupRepository> logger)
        {
            _connectionString = connectionString ??
                throw new ArgumentNullException(nameof(connectionString));
            _logger = logger ??
                throw new ArgumentNullException(nameof(logger));
        }

        public void CreateStudyGroup(StudyGroup studyGroup)
        {
            _logger.LogInformation("Добавление учебной группы");
            _logger.LogDebug("Объект: {json}", JsonConvert.SerializeObject(studyGroup));

            try
            {
                using var connection = new NpgsqlConnection(_connectionString.ConnectionString);
                var queryInsert = @"
                    INSERT INTO StudyGroups (Name, Category, StartDate, InstructorId)
                    VALUES (@Name, @Category, @StartDate, @InstructorId)";
                connection.Execute(queryInsert, studyGroup);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка при добавлении учебной группы");
                throw;
            }
        }

        public void UpdateStudyGroup(StudyGroup studyGroup)
        {
            _logger.LogInformation("Редактирование учебной группы");
            _logger.LogDebug("Объект: {json}", JsonConvert.SerializeObject(studyGroup));

            try
            {
                using var connection = new NpgsqlConnection(_connectionString.ConnectionString);
                var queryUpdate = @"
                    UPDATE StudyGroups
                    SET Name = @Name,
                        Category = @Category,
                        StartDate = @StartDate,
                        InstructorId = @InstructorId
                    WHERE Id = @Id";
                connection.Execute(queryUpdate, studyGroup);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка при редактировании учебной группы");
                throw;
            }
        }

        public void DeleteStudyGroup(int id)
        {
            _logger.LogInformation("Удаление учебной группы");
            _logger.LogDebug("Объект: {id}", id);

            try
            {
                using var connection = new NpgsqlConnection(_connectionString.ConnectionString);
                var queryDelete = "DELETE FROM StudyGroups WHERE Id = @id";
                connection.Execute(queryDelete, new { id });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка при удалении учебной группы");
                throw;
            }
        }

        public StudyGroup ReadStudyGroupById(int id)
        {
            _logger.LogInformation("Получение учебной группы по идентификатору");
            _logger.LogDebug("Объект: {id}", id);

            try
            {
                using var connection = new NpgsqlConnection(_connectionString.ConnectionString);
                var querySelect = "SELECT * FROM StudyGroups WHERE Id = @id";
                var group = connection.QueryFirst<StudyGroup>(querySelect, new { id });
                _logger.LogDebug("Найденный объект: {json}", JsonConvert.SerializeObject(group));
                return group;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка при поиске учебной группы");
                throw;
            }
        }

        public IEnumerable<StudyGroup> ReadStudyGroups()
        {
            _logger.LogInformation("Получение всех учебных групп");

            try
            {
                using var connection = new NpgsqlConnection(_connectionString.ConnectionString);

                // ✅ Добавляем JOIN и выбор ФИО инструктора
                var querySelect = @"
            SELECT sg.Id, sg.Name, sg.Category, sg.StartDate, sg.InstructorId,
                   CONCAT(i.LastName, ' ', i.FirstName) AS InstructorFullName
            FROM StudyGroups sg
            JOIN Instructors i ON sg.InstructorId = i.Id
            ORDER BY sg.StartDate DESC";

                var groups = connection.Query<StudyGroup>(querySelect).ToList();
                _logger.LogDebug("Полученные объекты: {json}", JsonConvert.SerializeObject(groups));
                return groups;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка при чтении учебных групп");
                throw;
            }
        }
    }
}