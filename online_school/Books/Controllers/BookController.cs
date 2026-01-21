using Microsoft.AspNetCore.Mvc;
using online_school.Books.Dto;
using online_school.Books.Exceptions;
using online_school.Books.Service;

namespace online_school.Books
{
    [ApiController]
    [Route("api/v2/[controller]")]
    public class BookController : ControllerBase
    {
        private readonly IQueryServiceBook _query;

        public BookController(IQueryServiceBook query)
        {
            _query = query;
        }

        [HttpGet("allBooks")]
        public async Task<ActionResult<List<BookResponse>>> GetAllBooksAsync()
        {
            try
            {
                var response = await _query.GetAllBooksAsync();
                return Ok(response);
            }
            catch (BookNotFoundException ex)
            {
                return NotFound(ex.Message);
            }
        }

        [HttpGet("byStudent/{studentId}")]
        public async Task<ActionResult<List<BookResponse>>> GetByStudentId([FromRoute] int studentId)
        {
            try
            {
                var response = await _query.GetBooksByStudentIdAsync(studentId);
                return Ok(response);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}
