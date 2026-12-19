using ProjectAutoschool.Entities;
using System.Collections.Generic;

public interface IPaymentRepository
{
    IEnumerable<Payment> ReadPayments();
    void CreatePayment(Payment payment);
    void DeletePayment(int id);
    decimal GetTotalPaid(int studentId);  // ← добавить
}