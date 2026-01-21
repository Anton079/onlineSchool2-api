using Microsoft.AspNetCore.Mvc;
using online_school.Courses.Dto;
using online_school.Courses.Exceptions;
using online_school.Courses.Service;

namespace online_school.Courses.Controller
{
    [ApiController]
    [Route("api/[controller]")]
    public class CourseController : ControllerBase
    {
        private readonly ICommandServiceCourse _command;
        private readonly IQueryServiceCourse _query;

        public CourseController(ICommandServiceCourse command, IQueryServiceCourse query)
        {
            _command = command;
            _query = query;
        }

        [HttpGet("getAllCourseAsync")]
        public async Task<ActionResult<List<CourseResponse>>> GetAll()
        {
            try
            {
                var response = await _query.GetAllAsync();
                return Ok(response);
            }
            catch (CourseNotFoundException ex)
            {
                return NotFound(ex.Message);
            }
        }

        [HttpGet("getByDepartment")]
        public async Task<ActionResult<List<CourseResponse>>> GetByDepartment([FromQuery] string department)
        {
            try
            {
                var response = await _query.GetByDepartmentAsync(department);
                return Ok(response);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPost("addCourse")]
        public async Task<ActionResult<CourseResponse>> AddCourse([FromBody] CourseRequest request)
        {
            try
            {
                var added = await _command.AddCourseAsync(request);
                return Ok(added);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPut("updateCourse")]
        public async Task<ActionResult<CourseResponse>> UpdateCourse([FromQuery] int id, [FromBody] CourseUpdateRequest request)
        {
            try
            {
                var updated = await _command.UpdateCourseAsync(id, request);
                return Ok(updated);
            }
            catch (CourseNotFoundException ex)
            {
                return NotFound(ex.Message);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpDelete("deleteCourse")]
        public async Task<ActionResult<bool>> DeleteCourse([FromQuery] int id)
        {
            try
            {
                var ok = await _command.DeleteCourseAsync(id);
                return Ok(ok);
            }
            catch (CourseNotFoundException ex)
            {
                return NotFound(ex.Message);
            }
        }
    }
}
