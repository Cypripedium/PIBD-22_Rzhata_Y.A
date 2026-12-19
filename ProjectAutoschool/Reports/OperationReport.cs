using Microsoft.Extensions.Logging;
using ProjectAutoschool.Repositories;

namespace ProjectAutoschool.Reports
{
    internal class OperationReport
    {
        private readonly IPaymentRepository _paymentRepository;
        private readonly IInternalExamRepository _internalExamRepository;
        private readonly IGIBDDStatementRepository _gibddStatementRepository;
        private readonly ILogger<OperationReport> _logger;

        public OperationReport(IPaymentRepository paymentRepository,
                               IInternalExamRepository internalExamRepository,
                               IGIBDDStatementRepository gibddStatementRepository,
                               ILogger<OperationReport> logger)
        {
            _paymentRepository = paymentRepository ??
                throw new ArgumentNullException(nameof(paymentRepository));
            _internalExamRepository = internalExamRepository ??
                throw new ArgumentNullException(nameof(internalExamRepository));
            _gibddStatementRepository = gibddStatementRepository ??
                throw new ArgumentNullException(nameof(gibddStatementRepository));
            _logger = logger ??
                throw new ArgumentNullException(nameof(logger));
        }

        public bool CreateReport(string filePath, DateTime dateFrom, DateTime dateTo)
        {


            try
            {
                _logger.LogInformation("\n\n");
                _logger.LogInformation("СОООООООООООООООЗДААААААААНИИИИИИИИИЕЕЕЕЕЕЕЕЕЕЕ ОТЧЕТА");
                _logger.LogInformation("Время начала: {startTime}", DateTime.Now.ToString("dd.MM.yyyy HH:mm:ss"));
                _logger.LogInformation("Путь к файлу: {filePath}", filePath);
                _logger.LogInformation("Период отчета: с {dateFrom} по {dateTo}",
                    dateFrom.ToString("dd.MM.yyyy"), dateTo.ToString("dd.MM.yyyy"));
                var data = GetData(dateFrom, dateTo);

                _logger.LogInformation("Получено записей для отчета: {count}", data.Count - 2); // минус шапка и итого

                new ExcelBuilder(filePath)
                    .AddHeader("Сводный отчёт по курсантам", 0, 5)
                    .AddParagraph($"за период с {dateFrom:dd.MM.yyyy} по {dateTo:dd.MM.yyyy}", 0)
                    .AddTable([10, 15, 15, 15, 15], data)
                    .Build();

                _logger.LogInformation("ОТЧЕТ ПО ЭКСЕЕЕЛЮЮЮЮЮЮЮЮЮЮЮЮ  СОООООООООООООООЗДАН ВОТ ЛОГА");
                _logger.LogInformation("\n\n\n\n");
                _logger.LogInformation("Время завершения: {endTime}", DateTime.Now.ToString("dd.MM.yyyy HH:mm:ss"));
                _logger.LogInformation("Файл сохранен: {filePath}", filePath);
                _logger.LogInformation("Период отчета: с {dateFrom} по {dateTo}",
                    dateFrom.ToString("dd.MM.yyyy"), dateTo.ToString("dd.MM.yyyy"));

                return true;

                _logger.LogInformation("ПДФ ОТЧЕТ СДЕЛАЛИ");
                _logger.LogInformation("\n\n");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "=== ОШИБКА ПРИ СОЗДАНИИ СВОДНОГО ОТЧЕТА ПО КУРСАНТАМ ===");
                _logger.LogError("Время ошибки: {errorTime}", DateTime.Now.ToString("dd.MM.yyyy HH:mm:ss"));
                _logger.LogError("Период отчета: с {dateFrom} по {dateTo}",
                    dateFrom.ToString("dd.MM.yyyy"), dateTo.ToString("dd.MM.yyyy"));
                return false;
            }
        }

        private List<string[]> GetData(DateTime dateFrom, DateTime dateTo)
        {
            _logger.LogDebug("Начало получения данных для отчета");

            var payments = _paymentRepository.ReadPayments()
                .Where(p => p.PaymentDate >= dateFrom && p.PaymentDate <= dateTo)
                .ToList();
            _logger.LogDebug("Получено оплат за период: {count}", payments.Count);

            var exams = _internalExamRepository.ReadInternalExams()
                .Where(e => e.ExamDate >= dateFrom && e.ExamDate <= dateTo)
                .ToList();
            _logger.LogDebug("Получено внутренних экзаменов за период: {count}", exams.Count);

            var statements = _gibddStatementRepository.ReadGIBDDStatements()
                .Where(s => s.ExamDate >= dateFrom && s.ExamDate <= dateTo)
                .ToList();
            _logger.LogDebug("Получено ведомостей ГИБДД за период: {count}", statements.Count);

            var studentIds = payments.Select(p => p.StudentId)//linq запрос
                .Union(exams.Select(e => e.StudentId))
                .Union(statements.SelectMany(s => s.Students.Select(st => st.StudentId)))
                .Distinct()
                .ToList();

            _logger.LogDebug("Уникальных курсантов в операциях за период: {count}", studentIds.Count);

            var rows = new List<string[]>();

            foreach (var studentId in studentIds)
            {
                var totalPayments = payments
                    .Where(p => p.StudentId == studentId)
                    .Sum(p => p.Amount);

                var examCount = exams
                    .Count(e => e.StudentId == studentId);

                var gibddCount = statements
                    .Count(s => s.Students.Any(st => st.StudentId == studentId));

                var studentName = payments.FirstOrDefault(p => p.StudentId == studentId)?.StudentFullName
                    ?? exams.FirstOrDefault(e => e.StudentId == studentId)?.StudentFullName
                    ?? "Неизвестный курсант";

                rows.Add(new[]
                {
                    studentName,
                    totalPayments.ToString("N2"),
                    examCount.ToString(),
                    gibddCount.ToString(),
                    (totalPayments > 0 ? "✓" : "—") + " " +
                    (examCount > 0 ? "✓" : "—") + " " +
                    (gibddCount > 0 ? "✓" : "—")
                });
            }

            var totalRow = new[]
            {
                "ИТОГО",
                payments.Sum(p => p.Amount).ToString("N2"),
                exams.Count.ToString(),
                statements.Sum(s => s.Students.Count()).ToString(),
                ""
            };

            var result = new List<string[]>
            {
                new[] { "Курсант", "Сумма оплат, руб.", "Внутр. экзамены", "Экзамены ГИБДД", "Статус" }
            };
            result.AddRange(rows);
            result.Add(totalRow);

            _logger.LogDebug("Данные для отчета сформированы");
            return result;
        }
    }
}