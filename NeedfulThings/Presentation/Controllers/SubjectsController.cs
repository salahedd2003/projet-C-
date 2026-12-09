using Microsoft.AspNetCore.Mvc;
using NeedfulThings.Application.DTOs;
using NeedfulThings.Application.Services;

namespace NeedfulThings.Presentation.Controllers
{

    [ApiController]
    [Route("api/subjects")]
    public class SubjectsController(SubjectService Sservice) : ControllerBase
    {
        [HttpGet]
        public async Task<ActionResult<IEnumerable<SubjectDto>>> GetAll()
        {

            var subjects = await Sservice.GetAllAsync();
            return Ok(subjects);

        }

        [HttpGet("{id}")]
        public async Task<ActionResult<SubjectDto>> GetSubject(int id)
        {

            var subject = await Sservice.GetById(id);
            if (subject == null)
                return NotFound();

            return Ok(subject);

        }

        [HttpGet("{id}/books")]
        public async Task<ActionResult<IEnumerable<BookDto>>> GetBooks(int id) 
        {
        
            var books = await Sservice.GetBooks(id);
            if (books == null)
                return NotFound();
            return Ok(books);
        
        }
    }
}
