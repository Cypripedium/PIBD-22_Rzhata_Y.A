using Microsoft.Extensions.Logging;

namespace ProjectAutoschool.Reports
{
    internal class ChartReport
    {
        private readonly IPaymentRepository _paymentRepository;
        private readonly ILogger<ChartReport> _logger;

        public ChartReport(IPaymentRepository paymentRepository,
                           ILogger<ChartReport> logger)
        {
            _paymentRepository = paymentRepository ??
                throw new ArgumentNullException(nameof(paymentRepository));
            _logger = logger ??
                throw new ArgumentNullException(nameof(logger));
        }

        [Obsolete]
        public bool CreateChart(string filePath, DateTime dateFrom, DateTime dateTo)
        {
            try
            {
                var data = GetData(dateFrom, dateTo);

                var builder = new PdfBuilder(filePath)
                    .AddHeader("Распределение оплат")
                    .AddParagraph($"за период с {dateFrom:dd.MM.yyyy} по {dateTo:dd.MM.yyyy}");

                if (data.Count == 0)
                {
                    builder.AddParagraph("Нет данных для отображения диаграммы");
                }
                else
                {
                    builder.AddPieChart(
                        $"Оплаты по курсантам",
                        data);
                }

                builder.Build();
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка при формировании отчёта");
                return false;
            }
        }

        private List<(string Caption, double Value)> GetData(DateTime dateFrom, DateTime dateTo)
        {
            return _paymentRepository.ReadPayments()
                .Where(p => p.PaymentDate >= dateFrom && p.PaymentDate <= dateTo)
                .GroupBy(p => p.StudentFullName,
                         (key, group) => new
                         {
                             StudentName = key,
                             TotalAmount = group.Sum(p => (double)p.Amount)
                         })
                .Select(x => (x.StudentName, x.TotalAmount))
                .ToList();
        }
    }
}