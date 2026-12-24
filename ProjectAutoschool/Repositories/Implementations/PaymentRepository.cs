using ProjectAutoschool.Entities;
using System;
using System.Collections.Generic;

namespace ProjectAutoschool.Repositories.Implementations
{
    internal class PaymentRepository : IPaymentRepository
    {
        public void CreatePayment(Payment payment)
        {
            throw new NotImplementedException();
        }

        public void DeletePayment(int id)
        {
            throw new NotImplementedException();
        }

        public decimal GetTotalPaid(int studentId)
        {
            throw new NotImplementedException();
        }

        public IEnumerable<Payment> ReadPayments()
        {
            throw new NotImplementedException();
        }
    }
}