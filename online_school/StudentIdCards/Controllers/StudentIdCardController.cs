using Microsoft.AspNetCore.Mvc;
using online_school.StudentIdCards.Dto;
using online_school.StudentIdCards.Exceptions;
using online_school.StudentIdCards.Service;

namespace online_school.StudentIdCards
{
    [ApiController]
    [Route("api/v1/[controller]")]
    public class StudentIdCardController : ControllerBase
    {
        private readonly ICommandServiceStudentIdCard _command;
        private readonly IQueryServiceStudentIdCard _query;

        public StudentIdCardController(ICommandServiceStudentIdCard command, IQueryServiceStudentIdCard query)
        {
            _command = command;
            _query = query;
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<StudentIdCardResponse>> GetById([FromRoute] int id)
        {
            try
            {
                var response = await _query.GetByIdAsync(id);
                return Ok(response);
            }
            catch (StudentIdCardNotFoundException ex)
            {
                return NotFound(ex.Message);
            }
        }

        [HttpGet("byStudent/{studentId}")]
        public async Task<ActionResult<StudentIdCardResponse>> GetByStudentId([FromRoute] int studentId)
        {
            try
            {
                var response = await _query.GetByStudentIdAsync(studentId);
                return Ok(response);
            }
            catch (StudentIdCardNotFoundException ex)
            {
                return NotFound(ex.Message);
            }
        }

        [HttpPost("create")]
        public async Task<ActionResult<StudentIdCardResponse>> Create([FromBody] StudentIdCardRequest request)
        {
            try
            {
                var response = await _command.CreateAsync(request);
                return Created("", response);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPut("update/{id}")]
        public async Task<ActionResult<StudentIdCardResponse>> Update([FromRoute] int id, [FromBody] StudentIdCardUpdateRequest request)
        {
            try
            {
                var response = await _command.UpdateAsync(id, request);
                return Accepted("", response);
            }
            catch (StudentIdCardNotFoundException ex)
            {
                return NotFound(ex.Message);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpDelete("delete/{id}")]
        public async Task<ActionResult<bool>> Delete([FromRoute] int id)
        {
            try
            {
                var ok = await _command.DeleteAsync(id);
                return Accepted("", ok);
            }
            catch (StudentIdCardNotFoundException ex)
            {
                return NotFound(ex.Message);
            }
        }
    }
}
