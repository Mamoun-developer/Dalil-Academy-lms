using DalilAcademy.Core.DTOs;
using DalilAcademy.Core.Entities;
using DalilAcademy.Core.Service;
using DalilAcadmy.Infra.Service;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace DalilAcademy.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
public class EnrollmentsController(IEnrollmentServices enrollmentServices, IPaymentService paymentService) : ControllerBase
{
    [HttpGet("{studentId:int}/enrollments/{courseId:int}")]
    public async Task<ActionResult<CourseEnrollmentResponseDto>> GetEnrollment(int studentId, int courseId)
    {
        var enrollment = await enrollmentServices.GetEnrollmentAsync(studentId, courseId);
        return Ok(enrollment);
    }

    [HttpPost("{studentId:int}/enrollments")]
    public async Task<ActionResult<CourseEnrollmentResponseDto>> EnrollStudent(
        int studentId,
        [FromBody] CreateStudentEnrollmentDto dto)
    {
        var result = await enrollmentServices.CreateEnrollmentAsync(studentId, dto);

        return CreatedAtAction(
            nameof(GetEnrollment),
            new { studentId = studentId, courseId = dto.CourseId },
            result
        );
    }

    [HttpGet]
    public async Task<ActionResult<PageResultDto<EnrollmentsResponseDto>>> GetAllEnrollments(
        [FromQuery] int page = 1, 
        [FromQuery] int pageSize = 10)
    {
        var result = await enrollmentServices.GetAllEnrollmentsAsync(page, pageSize);
        return Ok(result);
    }

    [HttpGet("student/{studentId:int}")]
    public async Task<ActionResult<IEnumerable<CourseEnrollmentResponseDto>>> GetEnrollmentsByStudent(int studentId)
    {
        var result = await enrollmentServices.GetEnrollmentsByStudentIdAsync(studentId);
        return Ok(result);
    }

    [HttpGet("course/{courseId:int}")]
    public async Task<ActionResult<IEnumerable<StudentEnrollmentResponseDto>>> GetEnrollmentsByCourse(int courseId)
    {
        var result = await enrollmentServices.GetEnrollmentsByCourseIdAsync(courseId);
        return Ok(result);
    }

    [HttpGet("{studentId:int}/enrollments/{courseId:int}/check")]
    public async Task<ActionResult<bool>> IsEnrolled(int studentId, int courseId)
    {
        var isEnrolled = await enrollmentServices.IsEnrolledAsync(studentId, courseId);
        return Ok(isEnrolled);
    }

    [HttpDelete("{studentId:int}/enrollments/{courseId:int}")]
    public async Task<IActionResult> DeleteEnrollment(int studentId, int courseId)
    {
        await enrollmentServices.DeleteEnrollmentAsync(studentId, courseId);
        return NoContent();
    }

        [HttpPost("{id:int}/pay")]
        [Authorize(Roles = Roles.Admin)]
        public async Task<ActionResult<PayEnrollmentResponseDto>> PayEnrollment(int id)
        {
            var result = await paymentService.PayEnrollmentAsync(id);
            return Ok(result);
        }

        [HttpPost("{id:int}/capture")]
        [Authorize(Roles = Roles.Admin)]
        public async Task<ActionResult<EnrollmentsResponseDto>> CaptureEnrollmentPayment(int id)
        {
            var result = await paymentService.CaptureEnrollmentPaymentAsync(id);
            return Ok(result);
        }
    }
}
