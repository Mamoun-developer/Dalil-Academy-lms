using DalilAcademy.Core.DTOs;
using DalilAcademy.Core.Entities;
using DalilAcademy.Core.Service;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;

namespace DalilAcademy.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    //primary constructor for courses
    public class CoursesController(ICourseService courseService) : ControllerBase
    {
        [HttpGet]
        [Route("")]
        [AllowAnonymous]
        
        public async Task<ActionResult<PageResultDto<CourseResponseDto>>> GetAll([FromQuery] int page = 1, [FromQuery] int pageSize = 10)
        {
            page = Math.Max(page, 1);
            pageSize = Math.Clamp(pageSize, 1, 50);
            return Ok(await courseService.GetPageAsync(page,pageSize));
        }


        [HttpGet]
        [Route("{id:int}")]
        [AllowAnonymous]
        public async Task<ActionResult<CourseResponseDto?>> GetById(int id)
        {
            var course = await courseService.GetByIdAsync(id);
            if (course is null)
                return NotFound();
            return Ok(course);
        }

        [HttpPost]
        [Authorize(Roles = Roles.Admin)]
        public async Task<ActionResult<CourseResponseDto>> Create(CourseCreateDto courseCreateDto)
        {
            var createdCourse = await courseService.CreateAsync(courseCreateDto);
            return CreatedAtAction(nameof(GetById), new { id = createdCourse.Id }, createdCourse);
        }

        [HttpPut]
        [Route("{id:int}")]
        [Authorize(Roles = Roles.Admin)]
        public async Task<ActionResult<CourseResponseDto>> Update(int id, UpdateCourseDto updatedCourse)
        {
            var course = await courseService.UpdateAsync(id, updatedCourse);
            if (course is null)
                return NotFound();
            return Ok(course);
        }


        [HttpDelete]
        [Route("{id:int}")]
        [Authorize(Roles = Roles.Admin)]
        public async Task<ActionResult<CourseResponseDto>> Delete(int id)
        { 
            var course = await courseService.DeleteAsync(id);
            if (course is null)
                return NotFound();
            return Ok(course);
            
        }

        [HttpGet]
        [Route("count")]
        [AllowAnonymous]
        public async Task<int> Count()
        {
            return await courseService.CountAsync();
        }

        [HttpGet]
        [Route("MaxPrice")]
        [AllowAnonymous]
        public async Task<decimal> MaxPrice()
        {
            return await courseService.GetMaxPriceAsync();
        }

        [HttpGet]
        [Route("MinPrice")]
        [AllowAnonymous]
        public async Task<decimal> MinPrice()
        {
            return await courseService.GetMinPriceAsync();
        }


        [HttpGet("{courseId:int}/students")]
        [Authorize(Roles = Roles.Admin)]
        public async Task<ActionResult<List<StudentResponseDto>>> GetCourseStudents(int courseId)
        {
            var students = await courseService.GetPaidStudentsByCourseIdAsync(courseId);
            return Ok(students);
        }

    }

}


