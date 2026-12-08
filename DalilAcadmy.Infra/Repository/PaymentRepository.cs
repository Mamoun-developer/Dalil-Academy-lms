using DalilAcademy.Core.Entities;
using DalilAcademy.Core.Enums;
using DalilAcademy.Core.Repository;
using DalilAcadmy.Infra.Data;
using Microsoft.EntityFrameworkCore;

namespace DalilAcadmy.Infra.Repository
{
    public class PaymentRepository(AppDbContext dbContext) : IPaymentRepository
    {
        public async Task<Payment> CreateAsync(Payment payment)
        {
            dbContext.Payments.Add(payment);
            await dbContext.SaveChangesAsync();
            return payment;
        }

        public async Task<Payment?> GetLatestCreatedByEnrollmentIdAsync(int enrollmentId)
        {
            return await dbContext.Payments
                .Where(p => p.EnrollmentId == enrollmentId && p.Status == PaymentStatus.Created)
                .OrderByDescending(p => p.CreatedAt)
                .FirstOrDefaultAsync();
        }

        public async Task UpdateAsync(Payment payment)
        {
            dbContext.Payments.Update(payment);
            await dbContext.SaveChangesAsync();
        }
    }
}