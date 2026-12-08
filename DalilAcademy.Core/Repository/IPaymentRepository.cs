using DalilAcademy.Core.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace DalilAcademy.Core.Repository
{

    public interface IPaymentRepository
    {
        Task<Payment> CreateAsync(Payment payment);
        Task<Payment?> GetLatestCreatedByEnrollmentIdAsync(int enrollmentId);
        Task UpdateAsync(Payment payment);
    }
}
    
