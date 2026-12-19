using ProjectAutoschool.Entities;

public interface IPaymentRepository
{
    IEnumerable<Payment> ReadPayments();
    void CreatePayment(Payment payment);
    void DeletePayment(int id);
    decimal GetTotalPaid(int studentId);  // ← добавить
}