using DalilAcademy.Core.DTOs;

namespace DalilAcademy.Core.Service
{
    public interface IPaymentService
    {
        Task<PayEnrollmentResponseDto> PayEnrollmentAsync(int enrollmentId);
        Task<EnrollmentsResponseDto> CaptureEnrollmentPaymentAsync(int enrollmentId);
    }
}