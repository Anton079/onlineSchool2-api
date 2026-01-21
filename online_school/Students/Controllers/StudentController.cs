using Microsoft.AspNetCore.Mvc;
using online_school.Books.Dto;
using online_school.Books.Exceptions;
using online_school.Enrolments.Dto;
using online_school.Enrolments.Exceptions;
using online_school.Students.Dto;
using online_school.Students.Exceptions;
using online_school.Students.Service;

namespace online_school.Students
{
    [ApiController]
    [Route("api/v1/[controller]")]
    public class StudentController : ControllerBase
    {
        private readonly IQueryServiceStudent _query;
        private readonly ICommandServiceStudent _command;

        public StudentController(ICommandServiceStudent command, IQueryServiceStudent query)
        {
            _query = query;
            _command = command;
        }

        [HttpGet("allStudents")]
        public async Task<ActionResult<List<StudentResponse>>> GetAllStudentsAsync()
        {
            try
            {
                var response = await _query.GetAllAsync();
                return Ok(response);
            }
            catch (StudentNotFoundException ex)
            {
                return NotFound(ex.Message);
            }
        }

        [HttpPost("create")]
        public async Task<ActionResult<StudentResponse>> CreateAsync([FromBody] StudentRequest studentRequest)
        {
            try
            {
                var response = await _command.CreateAsync(studentRequest);
                return Created("", response);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPost("addBook")]
        public async Task<ActionResult<BookResponse>> AddBookAsync([FromBody] BookRequest bookRequest)
        {
            try
            {
                var response = await _command.AddBookAsync(bookRequest);
                return Created("", response);
            }
            catch (StudentNotFoundException ex)
            {
                return NotFound(ex.Message);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPost("addEnrolment")]
        public async Task<ActionResult<EnrolmentResponse>> AddEnrolmentAsync([FromBody] EnrolmentRequest request)
        {
            try
            {
                var response = await _command.CreateEnrolmentAsync(request);
                return Created("", response);
            }
            catch (StudentNotFoundException ex)
            {
                return NotFound(ex.Message);
            }
            catch (EnrolmentAlreadyExistsException ex)
            {
                return Conflict(ex.Message);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPut("updateStudent/{id}")]
        public async Task<ActionResult<StudentResponse>> UpdateStudentAsync([FromRoute] int id, [FromBody] StudentUpdateRequest update)
        {
            try
            {
                var response = await _command.UpdateStudentAsync(id, update);
                return Accepted("", response);
            }
            catch (StudentNotFoundException ex)
            {
                return NotFound(ex.Message);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPut("updateBook/{idstudent}/{idbook}")]
        public async Task<ActionResult<BookResponse>> UpdateBookAsync(
            [FromRoute] int idstudent,
            [FromRoute] int idbook,
            [FromBody] BookUpdateRequest bookupdate)
        {
            try
            {
                var response = await _command.UpdateBookAsync(idstudent, idbook, bookupdate);
                return Accepted("", response);
            }
            catch (StudentNotFoundException ex)
            {
                return NotFound(ex.Message);
            }
            catch (BookNotFoundException ex)
            {
                return NotFound(ex.Message);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPut("updateEnrolment")]
        public async Task<ActionResult<EnrolmentResponse>> UpdateEnrolmentAsync([FromBody] EnrolmentUpdateRequest request)
        {
            try
            {
                var response = await _command.UpdateEnrolmentAsync(request);
                return Accepted("", response);
            }
            catch (StudentNotFoundException ex)
            {
                return NotFound(ex.Message);
            }
            catch (EnrolmentNotFoundException ex)
            {
                return NotFound(ex.Message);
            }
            catch (EnrolmentAlreadyExistsException ex)
            {
                return Conflict(ex.Message);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPut("updateEnrolment/{idEnrolment}")]
        public async Task<ActionResult<EnrolmentResponse>> UpdateEnrolmentCompat(
            [FromRoute] int idEnrolment,
            [FromBody] EnrolmentUpdateRequest request)
        {
            return await UpdateEnrolmentAsync(request);
        }

        [HttpDelete("DeleteStudent/{id}")]
        public async Task<ActionResult<bool>> DeleteStudentAsync([FromRoute] int id)
        {
            try
            {
                var ok = await _command.DeleteStudentAsync(id);
                return Accepted("", ok);
            }
            catch (StudentNotFoundException ex)
            {
                return NotFound(ex.Message);
            }
        }

        [HttpDelete("DeleteBook/{studentid}/{bookid}")]
        public async Task<ActionResult<bool>> DeleteBookAsync([FromRoute] int studentid, [FromRoute] int bookid)
        {
            try
            {
                var ok = await _command.DeleteBookAsync(studentid, bookid);
                return Accepted("", ok);
            }
            catch (StudentNotFoundException ex)
            {
                return NotFound(ex.Message);
            }
            catch (BookNotFoundException ex)
            {
                return NotFound(ex.Message);
            }
        }


        [HttpDelete("DeleteEnrolment/{studentId}/{courseId}")]
        public async Task<ActionResult<bool>> DeleteEnrolmentAsync([FromRoute] int studentId, [FromRoute] int courseId)
        {
            try
            {
                var ok = await _command.DeleteEnrolmentAsync(studentId, courseId);
                return Accepted("", ok);
            }
            catch (EnrolmentNotFoundException ex)
            {
                return NotFound(ex.Message);
            }
        }
    }
}
