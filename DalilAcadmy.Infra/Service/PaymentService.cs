using DalilAcademy.Core.DTOs;
using DalilAcademy.Core.Entities;
using DalilAcademy.Core.Enums;
using DalilAcademy.Core.Exceptions;
using DalilAcademy.Core.Mappings;
using DalilAcademy.Core.Repository;
using DalilAcademy.Core.Service;
using DalilAcademy.Core.Settings;
using Microsoft.Extensions.Options;

namespace DalilAcadmy.Infra.Service
{
    public class PaymentService(
        IEnrollmentRepository enrollmentRepository,
        IPaymentRepository paymentRepository,
        IPaymentGateway paymentGateway,
        IOptions<PayPalSettings> options) : IPaymentService
    {
        private readonly PayPalSettings settings = options.Value;

        public async Task<PayEnrollmentResponseDto> PayEnrollmentAsync(int enrollmentId)
        {
            var enrollment = await enrollmentRepository.GetByIdAsync(enrollmentId)
                ?? throw new NotFoundException($"Enrollment with ID {enrollmentId} not found.");

            if (enrollment.Status == EnrollmentStatus.Paid)
                throw new ConflictException("Enrollment is already paid.");

            var amountUsd = Math.Round(enrollment.Course!.Price * settings.JodToUsdRate, 2);
            var orderResult = await paymentGateway.CreateOrderAsync(amountUsd);

            var payment = new Payment
            {
                EnrollmentId = enrollment.Id,
                Amount = amountUsd,
                Currency = "USD",
                PayPalOrderId = orderResult.OrderId,
                Status = PaymentStatus.Created,
                CreatedAt = DateTime.UtcNow
            };

            var savedPayment = await paymentRepository.CreateAsync(payment);

            return new PayEnrollmentResponseDto(
                savedPayment.Id,
                savedPayment.PayPalOrderId,
                savedPayment.Amount,
                savedPayment.Currency,
                orderResult.ApprovalUrl);
        }

        public async Task<EnrollmentsResponseDto> CaptureEnrollmentPaymentAsync(int enrollmentId)
        {
            var enrollment = await enrollmentRepository.GetByIdAsync(enrollmentId)
                ?? throw new NotFoundException($"Enrollment with ID {enrollmentId} not found.");

            if (enrollment.Status == EnrollmentStatus.Paid)
                throw new ConflictException("Enrollment is already paid.");

            var payment = await paymentRepository.GetLatestCreatedByEnrollmentIdAsync(enrollmentId)
                ?? throw new PaymentFailedException("Call /pay first.");

            var isCaptured = await paymentGateway.CaptureOrderAsync(payment.PayPalOrderId);

            if (!isCaptured)
            {
                payment.Status = PaymentStatus.Failed;
                await paymentRepository.UpdateAsync(payment);
                throw new PaymentFailedException("Payment capture failed or was not approved yet.");
            }

            payment.Status = PaymentStatus.Completed;
            payment.PaidAt = DateTime.UtcNow;
            await paymentRepository.UpdateAsync(payment);

            enrollment.Status = EnrollmentStatus.Paid;
            await enrollmentRepository.UpdateAsync(enrollment);

            return enrollment.ToEnrollmentsResponseDto();
        }
    }
}