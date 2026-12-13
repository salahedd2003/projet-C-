using Microsoft.AspNetCore.Mvc;
using NeedfulThings.Application.DTOs;
using NeedfulThings.Application.Services;

namespace NeedfulThings.Presentation.Controllers
{
    [ApiController]
    [Route("api/authors")]
    public class AuthorsController(AuthorService service) : ControllerBase
    {
        [HttpGet]
        public async Task<ActionResult<IEnumerable<AuthorDto>>> GetAll()
        {
            var auteurs = await service.GetAllAsync();
            return Ok(auteurs);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<AuthorDto>> GetById(int id)
        {
            var auteur = await service.GetById(id);
            if (auteur == null)
                return NotFound();
            return Ok(auteur);
        }

        [HttpGet("{id}/books")]
        public async Task<ActionResult<IEnumerable<BookDto>>> GetBooks(int id)
        {
            var books = await service.GetBooks(id);
            if (books == null)
                return NotFound();
            return Ok(books);
        }

        [HttpPost]
        public async Task<ActionResult<AuthorDto>> Create([FromBody] AuthorCreateDto dto)
        {
            try
            {
                var created = await service.Add(dto);
                return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] AuthorCreateDto dto)
        {
            try
            {
                var updated = await service.Update(id, dto);
                if (!updated)
                    return NotFound();
                return NoContent();
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}