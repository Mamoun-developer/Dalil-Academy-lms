using DalilAcademy.Core.DTOs;
using DalilAcademy.Core.Service;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace DalilAcademy.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class InstructorsController(IInstructorServices instructorServices) : ControllerBase
    {
        [HttpGet]
        public async Task<ActionResult<PageResultDto<InstructorResponseDto>>> GetAll(
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 10)
        {
            var result = await instructorServices.GetAllInstructorsAsync(page, pageSize);
            return Ok(result);
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<InstructorResponseDto>> GetById(int id)
        {
            var instructor = await instructorServices.GetInstructorByIdAsync(id);
            return Ok(instructor);
        }

        [HttpPost]
        public async Task<ActionResult<InstructorResponseDto>> Create([FromBody] CreateInstructorDto dto)
        {
            var createdInstructor = await instructorServices.CreateInstructorAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = createdInstructor.Id }, createdInstructor);
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, [FromBody] UpdateInstructorDto dto)
        {
            await instructorServices.UpdateInstructorAsync(id, dto);
            return NoContent();
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            await instructorServices.DeleteInstructorAsync(id);
            return NoContent();
        }
    }
}
