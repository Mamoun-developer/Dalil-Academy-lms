using System;
using System.Collections.Generic;
using System.Text;

namespace DalilAcademy.Core.DTOs
{
    public record PayEnrollmentResponseDto(
        int PaymentId,
        string OrderId,
        decimal Amount,
        string Currency,
        string ApprovalUrl);
}
