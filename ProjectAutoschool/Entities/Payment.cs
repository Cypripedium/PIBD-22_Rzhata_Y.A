using System.ComponentModel;

namespace ProjectAutoschool.Entities
{
    public class Payment
    {
        
        public int Id { get; init; }

        
        public int StudentId { get; private set; }

        [DisplayName("Дата оплаты")]
        public DateTime PaymentDate { get; private set; }

        [DisplayName("Сумма, руб.")]
        public decimal Amount { get; private set; }

        [DisplayName("Курсант")]
        public string StudentFullName { get; set; } = string.Empty;  // ← для JOIN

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