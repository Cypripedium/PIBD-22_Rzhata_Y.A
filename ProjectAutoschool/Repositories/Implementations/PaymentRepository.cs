using Dapper;
using ProjectAutoschool.Entities;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using Npgsql;
using System;
using System.Collections.Generic;

namespace ProjectAutoschool.Repositories.Implementations
{
    internal class PaymentRepository : IPaymentRepository
    {
        private readonly IConnectionString _connectionString;
        private readonly ILogger<PaymentRepository> _logger;

        public PaymentRepository(IConnectionString connectionString,
                                 ILogger<PaymentRepository> logger)
        {
            _connectionString = connectionString ??
                throw new ArgumentNullException(nameof(connectionString));
            _logger = logger ??
                throw new ArgumentNullException(nameof(logger));
        }

        public void CreatePayment(Payment payment)
        {
            _logger.LogInformation("Добавление оплаты");
            _logger.LogDebug("Объект: {json}", JsonConvert.SerializeObject(payment));

            try
            {
                using var connection = new NpgsqlConnection(_connectionString.ConnectionString);
                var queryInsert = @"
                    INSERT INTO Payments (StudentId, PaymentDate, Amount)
                    VALUES (@StudentId, @PaymentDate, @Amount)";
                connection.Execute(queryInsert, payment);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка при добавлении оплаты");
                throw;
            }
        }

        public void DeletePayment(int id)
        {
            _logger.LogInformation("Удаление оплаты");
            _logger.LogDebug("Объект: {id}", id);

            try
            {
                using var connection = new NpgsqlConnection(_connectionString.ConnectionString);
                var queryDelete = "DELETE FROM Payments WHERE Id = @id";
                connection.Execute(queryDelete, new { id });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка при удалении оплаты");
                throw;
            }
        }

        public decimal GetTotalPaid(int studentId)
        {
            _logger.LogInformation("Получение суммы оплат курсанта");

            try
            {
                using var connection = new NpgsqlConnection(_connectionString.ConnectionString);
                var query = @"
            SELECT COALESCE(SUM(Amount), 0) 
            FROM Payments 
            WHERE StudentId = @studentId";
                return connection.QueryFirst<decimal>(query, new { studentId });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка при получении суммы оплат");
                throw;
            }
        }

        public IEnumerable<Payment> ReadPayments()
        {
            _logger.LogInformation("Получение всех оплат");

            try
            {
                using var connection = new NpgsqlConnection(_connectionString.ConnectionString);
                var querySelect = @"
                    SELECT p.Id, p.StudentId, p.PaymentDate, p.Amount,
                           CONCAT(s.LastName, ' ', s.FirstName) AS StudentFullName
                    FROM Payments p
                    JOIN Students s ON p.StudentId = s.Id
                    ORDER BY p.PaymentDate DESC";
                var payments = connection.Query<Payment>(querySelect);
                _logger.LogDebug("Полученные объекты: {json}", JsonConvert.SerializeObject(payments));
                return payments;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка при чтении оплат");
                throw;
            }
        }
    }
}