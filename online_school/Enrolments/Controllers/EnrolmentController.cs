using Microsoft.AspNetCore.Mvc;
using online_school.Enrolments.Dto;
using online_school.Enrolments.Service;

namespace online_school.Enrolments
{
    [ApiController]
    [Route("api/v1/[controller]")]
    public class EnrolmentController : ControllerBase
    {
        private readonly IQueryServiceEnrolment _query;

        public EnrolmentController(IQueryServiceEnrolment query)
        {
            _query = query;
        }

        [HttpGet("allEnrolments")]
        public async Task<ActionResult<List<EnrolmentResponse>>> GetAll()
        {
            var response = await _query.GetAllAsync();
            return Ok(response);
        }

        [HttpGet("byStudent/{studentId}")]
        public async Task<ActionResult<List<EnrolmentResponse>>> GetByStudent([FromRoute] int studentId)
        {
            var response = await _query.GetByStudentIdAsync(studentId);
            return Ok(response);
        }
    }
}
