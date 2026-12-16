using Microsoft.AspNetCore.Mvc;
using NeedfulThings.Application.DTOs;
using NeedfulThings.Application.Services;
using NeedfulThings.Domain.Entities;


namespace NeedfulThings.Presentation.Controllers
{
    [ApiController]
    [Route("api/sellers")]
    public class SellerController(SellerService service) : ControllerBase
    {

        [HttpGet]
        public async Task<ActionResult<IEnumerable<SellerDto>>> GetAll() 
        {
        
            var sellers = await service.GetAllAsync();
            return Ok(sellers);
        
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<SellerDto?>> GetById(int id) 
        {

            var seller = await service.GetById(id);
            if (seller == null)
                return NotFound();
            return Ok(seller);

        }

        [HttpPost]
        public async Task<ActionResult<SellerDto?>> AddSeller([FromBody] SellerCreateDto sellerDto) 
        {
            try
            {
                var seller = await service.AddSeller(sellerDto);
                return CreatedAtAction(nameof(GetById), new { id = seller.Id }, seller);
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(ex.Message);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet("{id}/books")]
        public async Task<ActionResult<IEnumerable<SellerBookDto>>> GetBooks(int id) 
        {
        
            var books = await service.Getbooks(id);
            if (books == null)
                return NotFound();
            return Ok(books);
        
        }
        [HttpPost("{id}/books")]
        public async Task <ActionResult<SellerBookDto>> AddSellerBook([FromBody] SellerBookCreateDto dto, int id)
        {
            try
            {
                var bookdto = await service.AddBook(dto, id);
                if (bookdto == null)
                    return NotFound();
                return CreatedAtAction(nameof(GetBooks), new { id }, bookdto);
            }
            catch(ArgumentException ex) 
            { return BadRequest(ex.Message); }
            catch(InvalidOperationException ex)
            { return Conflict(ex.Message);   }
        
        }

        [HttpPut("{id}/books/{bookId}")]
        public async Task <ActionResult> UpdateStock([FromBody] SellerBookUpdateDto dto,int id, int bookId) 
        {
            try 
            {

                var updated = await service.UpdateStock(id, bookId, dto);
                if (updated == false)
                    return NotFound();
                return NoContent();

            }
            catch (ArgumentException ex)
            { return BadRequest(ex.Message); }


        }

        [HttpDelete("{id}/books/{bookId}")]
        public async Task<ActionResult> RemoveBook(int id, int bookId) 
        {
            try
            {

                var removed = await service.RemoveBook(id, bookId);
                if (removed == false)
                    return NotFound();

                return NoContent();

            }
            catch (InvalidOperationException ex)
            { return Conflict(ex.Message); }


        }
    }
}
