using Microsoft.AspNetCore.Mvc;
using NeedfulThings.Application.DTOs;
using NeedfulThings.Application.Services;
using NeedfulThings.Domain.Entities;

namespace NeedfulThings.Presentation.Controllers
{
    [ApiController]
    [Route("api/books")]
    public class BooksController(BookService service) : ControllerBase
    {
        [HttpGet]
        public async Task<ActionResult<IEnumerable<BookDto>>> GetAll([FromQuery] int? authorId, int? subjectId, decimal? maxPrice, decimal? minPrice, bool? inStock) 
        {
           var books = await service.GetAll(authorId, subjectId,maxPrice,minPrice,inStock);
            return Ok(books);
        }
        [HttpGet("{id}")]
        public async Task<ActionResult<BookDto?>> GetById(int id) 
        {
            var book = await service.GetById(id);
            if (book == null)
                return NotFound();

            return Ok(book);
        }
        [HttpPost]
        public async Task<ActionResult<BookDto?>> AddBook([FromBody]BookCreateDto dto) 
        {
            try
            {
                var book = await service.AddBook(dto);
                return CreatedAtAction(nameof(GetById), new { id = book.Id }, book);

            }
            catch(InvalidOperationException ex)
            { return Conflict(ex.Message); }
            catch(ArgumentException ex)
            { return BadRequest(ex.Message); }
            
        }
        [HttpPut("{id}")]
        public async Task<ActionResult> UpdateBook([FromBody] BookCreateDto dto, int id) 
        {
            try 
            {
                var updated = await service.UpdateBook(id, dto);
                if(!updated)
                    return NotFound();
                return NoContent();

            }
            catch (InvalidOperationException ex)
            { return Conflict(ex.Message); }
            catch (ArgumentException ex)
            { return BadRequest(ex.Message); }
        }
        [HttpDelete("{id}")]
        public async Task<ActionResult> DeleteBook(int id) 
        {
            try 
            {
                var deleted = await service.DeleteBook(id);
                if(!deleted)
                    return NotFound();
                return NoContent();
            }
            catch (InvalidOperationException ex)
            { return Conflict(ex.Message); }

        }

        [HttpGet("{id}/author")]
        public async Task<ActionResult<AuthorDto>> GetBookAuthor(int id) 
        {
            var author = await service.GetAuthorBook(id);
            if(author == null)
                return NotFound();
            return Ok(author);
        }

        [HttpPut("{id}/author")]
        public async Task<ActionResult> UpdateBookAuthor([FromBody] BookAuthorUpdateDto dto, int id) 
        {
            try 
            {
                var updated = await service.UpdateBookAuthor(id, dto);
                if (!updated)
                    return NotFound();
                return NoContent();
            }
            catch (ArgumentException ex)
            { return BadRequest(ex.Message); }

        }
        [HttpGet("{id}/subject")]
        public async Task<ActionResult<SubjectDto>> GetBookSubject(int id) 
        {
            var subject = await service.GetSubjectBook(id);
            if (subject == null)
                return NotFound();
            return Ok(subject);
        }
        [HttpPut("{id}/subject")]
        public async Task<ActionResult> UpdateBookSubject([FromBody] BookSubjectUpdateDto dto, int id) 
        {
            try
            {
                var updated = await service.UpdateBookSubject(id, dto);
                if (!updated)
                    return NotFound();
                return NoContent();
            }
            catch (ArgumentException ex)
            { return BadRequest(ex.Message); }

        }
        [HttpGet("{id}/caddies")]
        public async Task<ActionResult<IEnumerable<CaddyDto?>>> GetBookCaddies(int id) 
        {
            var caddies = await service.GetBookCaddies(id);
            if (caddies == null)
                return NotFound();
            return Ok(caddies);
        }
        [HttpGet("{id}/sellers")]
        public async Task<ActionResult<IEnumerable<SellerDto?>>> GetBookSellers(int id) 
        {
            var sellers = await service.GetBookSellers(id);
            if (sellers == null)
                return NotFound();
            return Ok(sellers);
        }
    }
}
