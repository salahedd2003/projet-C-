using Microsoft.AspNetCore.Mvc;
using NeedfulThings.Application.DTOs;
using NeedfulThings.Application.Services;




namespace NeedfulThings.Presentation.Controllers
{

    [ApiController]
    [Route("api/caddies")]
    public class CaddyController(CaddyService service) : ControllerBase
    {
        [HttpGet]
        public async Task<ActionResult<IEnumerable<CaddyDto>?>> GetAllCaddies([FromQuery] DateTime? from, DateTime? to, bool? payed, int? clientId) 
        {
            try
            {
                var caddies = await service.GetAllCaddies(from, to, payed, clientId);
                return Ok(caddies);
            }
            catch(ArgumentException ex)
            { return BadRequest(ex.Message); }
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<CaddyDto?>> GetById(int id) 
        {
            var book = await service.GetById(id);
            if(book == null)
                return NotFound();
            return Ok(book);
        }

        [HttpGet("{id}/client")]
        public async Task<ActionResult<ClientDto?>> GetCaddyClient(int id)
        {
            var client = await service.GetCaddyClient(id);
            if (client == null)
                return NotFound();
            return Ok(client);
        }

        [HttpGet("{id}/items")]
        public async Task<ActionResult<IEnumerable<CaddyItemDto>?>> GetCaddyItems(int id) 
        {
            var items = await service.GetCaddyItems(id);
            if (items == null)
                return NotFound();
            return Ok(items);
        }

        [HttpPost("{id}/items")]
        public async Task<ActionResult> AddCaddyItem(int id,[FromBody] CaddyItemCreateDto dto) 
        {
            try
            {
               var added = await service.AddCaddyitem(dto, id);
               if(!added)
                    return NotFound();
                return Created();
            }
            catch (ArgumentException ex) { return BadRequest(ex.Message); }
            catch (InvalidOperationException ex) { return Conflict(ex.Message); }
        }

        [HttpPut("{idcaddy}/items/{bookId}")]
        public async Task<ActionResult> UpdateCaddyItem(int idcaddy, int bookId, [FromBody] CaddyItemUpdateDto dto) 
        {
            try
            {
                var updated = await service.UpdateCaddyItem(dto, bookId, idcaddy);
                if (!updated)
                    return NotFound();
                return NoContent();
            }
            catch (ArgumentException ex) { return BadRequest(ex.Message); }
            catch (InvalidOperationException ex) { return Conflict(ex.Message); }
        }

        [HttpDelete("{id}/items/{bookId}")]
        public async Task<ActionResult> DeleteCaddyItem(int id, int bookId) 
        {
            try
            {
                var deleted = await service.DeleteCaddyItem(id, bookId);
                if (!deleted)
                    return NotFound();
                return NoContent();
            }
            catch (ArgumentException ex) { return BadRequest(ex.Message); }
            catch (InvalidOperationException ex) { return Conflict(ex.Message); }
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult> DeleteCaddy(int id) 
        {
            try
            {
                var deleted = await service.DeleteCaddy(id);
                if (!deleted)
                    return NotFound();
                return NoContent();
            }
            catch (InvalidOperationException ex) { return Conflict(ex.Message); }
        }

        [HttpPost("{caddy}/pay")]
        public async Task<ActionResult> PayeCaddy(int caddy)
        {
            try
            {
                var payed = await service.PayeCaddy(caddy);
                if(!payed)
                    return NotFound();
                return NoContent();
            }
            catch (ArgumentException ex) { return BadRequest(ex.Message); }
            catch (InvalidOperationException ex) { return Conflict(ex.Message); }
        }

    }
}
