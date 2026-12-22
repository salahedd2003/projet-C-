using Humanizer;
using Microsoft.AspNetCore.Mvc;
using NeedfulThings.Application.DTOs;
using NeedfulThings.Application.Services;

namespace NeedfulThings.Presentation.Controllers
{
    [ApiController]
    [Route("api/clients")]
    public class ClientController(ClientService cservice, CaddyService caddyService) : ControllerBase
    {
        [HttpGet]
        public async Task<ActionResult<IEnumerable<ClientDto>>> GetAll()
        {
            var clients = await cservice.GetAllAsync();
            return Ok(clients);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<ClientDto>> GetById(int id)
        {
            var client = await cservice.GetById(id);
            if (client == null)
                return NotFound();
            return Ok(client);
        }

        [HttpPost]
        public async Task<ActionResult<ClientDto>> CreateClient([FromBody] ClientCreateDto dto)
        {
            try
            {
                var client = await cservice.AddClient(dto);
                return CreatedAtAction(nameof(GetById), new { id = client.Id }, client);

            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
               
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(ex.Message);
            }
        }
        [HttpPut("{Id}")]
        public async Task <ActionResult> UpdateClient(int id , [FromBody]  ClientCreateDto dto)
        {

            try
            {
                var updated = await cservice.UpdateClient(id, dto);
                if (updated == false)
                    return NotFound();

                return NoContent();
            }
            catch(ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (InvalidOperationException ex) 
            {
                return Conflict(ex.Message);
            }

        }
        [HttpDelete("{Id}")]
        public async Task <ActionResult> DeleteClient(int id) 
        {
            try 
            { 
                var deleted = await cservice.DeleteClient(id);
                if (deleted == false)
                    return NotFound();
                return NoContent();
            }
            catch(InvalidOperationException ex)
            {
                return Conflict(ex.Message);

            }

        }
        [HttpGet("{id}/caddies")]
        public async Task<ActionResult> GetClientCaddies(int id, DateTime? from, DateTime? to, bool? payed) 
        {
            try
            {
                var caddies = await caddyService.GetClientCaddies(id, from, to, payed);
                if (caddies == null)
                    return NotFound();

                return Ok(caddies);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);

            }
        }
        [HttpPost("{id}/caddies")]
        public async Task<ActionResult> AddClientCaddy(int id) 
        {

            var added = await caddyService.AddClientCaddy(id);
            if(added == null)
                return NotFound();

            return CreatedAtAction(nameof(GetById), new { Id = added.Id }, added);

        }
        [HttpGet("{id}/books")]
        public async Task<ActionResult<IEnumerable<BookDto>?>> GetClientBooks(int id) 
        {
            var books = await caddyService.GetClientBooks(id);
            if (books == null)
                return NotFound();

            return Ok(books);
        } 

    }
}
