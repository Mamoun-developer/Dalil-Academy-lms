using DalilAcademy.Core.DTOs;
using DalilAcademy.Core.Entities;
using DalilAcademy.Core.Service;
using DalilAcadmy.Infra.Repository;
using DalilAcadmy.Infra.Service;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Cors.Infrastructure;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using static DalilAcademy.Core.DTOs.Auth;

namespace DalilAcademy.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class StudentsController(IStudentService studentService) : ControllerBase
    {
        [HttpGet]
        [Route("")]
        [Authorize(Roles = Roles.Admin)]
        public async Task<ActionResult<PageResultDto<StudentResponseDto>>> GetAll([FromQuery] int page = 1, [FromQuery] int pageSize = 10)
        {
            page = Math.Max(page, 1);
            pageSize = Math.Clamp(pageSize, 1, 50);
            return Ok(await studentService.GetPageStudentsAsync(page, pageSize));
        }

        [HttpGet]
        [Route("{id:int}")]
        [Authorize(Roles = Roles.Admin)]
        public async Task<ActionResult<StudentResponseDto>> GetById(int id)
        {
            var student = await studentService.GetByIdAsync(id);

            if (student is null)
                return NotFound();
            return Ok(student);
        }

        [HttpPost]
        [Authorize(Roles = Roles.Admin)]
        public async Task<ActionResult<StudentResponseDto>> Create(CreateStudentDto createStudentDto)
        {
              var createdStudent = await studentService.CreateAsync(createStudentDto);
              return CreatedAtAction(nameof(GetById), new { id = createdStudent.Id }, createdStudent);
           
        }

        [HttpPut]
        [Route("{id:int}")]
        [Authorize(Roles = Roles.Admin)]
        public async Task<ActionResult<StudentResponseDto>> Update(int id, UpdateStudentDto updateStudentDto)
        {
            var student = await studentService.UpdateAsync(id, updateStudentDto);
            if (student is null)
                return NotFound();
            return Ok(student);
        }

        [HttpDelete]
        [Route("{id:int}")]
        [Authorize(Roles = Roles.Admin)]
        public async Task<ActionResult<StudentResponseDto>> Delete(int id)
        {
            var student = await studentService.DeleteAsync(id);
            if (student is null)
                return NotFound();
            return Ok(student);
        }



        [HttpGet]
        [Route("/students/count")]
        [Authorize(Roles = Roles.Admin)]
        public async Task<int> CountAsync()
        {
            return await studentService.CountAsync();
            
        }

        [HttpGet("me")]
        [Authorize(Roles = Roles.Student)]
        public async Task<ActionResult<StudentResponseDto>> GetMe()
        {
            // Extract the UserId claim (stored as NameIdentifier) from the authenticated user's JWT token
            var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);

            // Safely parse the string claim into an integer; return 401 Unauthorized if missing or invalid
            if (!int.TryParse(userIdClaim, out var userId))
                return Unauthorized();

            // Fetch the student's profile linked to this UserId
            var student = await studentService.GetByUserIdAsync(userId);

            return Ok(student);
        }

        [HttpGet("me/courses")]
        [Authorize(Roles = Roles.Student)]
        public async Task<ActionResult<List<CourseResponseDto>>> GetMyCourses()
        {
            // Extract the UserId claim from the authenticated student's JWT token
            var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);

            // Safely parse the claim into an integer; return 401 Unauthorized if invalid
            if (!int.TryParse(userIdClaim, out var userId))
                return Unauthorized();

            // Fetch all courses the authenticated student is enrolled in
            var courses = await studentService.GetCoursesByUserIdAsync(userId);

            return Ok(courses);
        }

    }
}
