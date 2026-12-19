using System.ComponentModel;

namespace ProjectAutoschool.Entities
{
    public class Payment
    {
        [DisplayName("Номер записи")]
        public int Id { get; init; }

        [DisplayName("Номер курсанта")]
        public int StudentId { get; private set; }

        [DisplayName("Дата оплаты")]
        public DateTime PaymentDate { get; private set; }

        [DisplayName("Сумма, руб.")]
        public decimal Amount { get; private set; }

        [DisplayName("Курсант")]
        public string StudentFullName { get; set; } = string.Empty;

        public static Payment CreateOperation(int id, int studentId,
                                               DateTime paymentDate, decimal amount)
        {
            return new Payment
            {
                Id = id,
                StudentId = studentId,
                PaymentDate = paymentDate,
                Amount = amount
            };
        }
    }
}