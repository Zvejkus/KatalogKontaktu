using KatalogKontaktu.Models;
using KatalogKontaktu.Repository;
using Microsoft.AspNetCore.Mvc;

namespace KatalogKontaktu.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ContactsController : ControllerBase
    {
        private readonly ContactRepository _repo;

        public ContactsController(ContactRepository repo)
        {
            _repo = repo;
        }

        // POST api/contacts - přidání nového kontaktu
        [HttpPost]
        public async Task<ActionResult<Contact>> Add(ContactCreateDto dto)
        {
            var contact = new Contact
            {
                FirstName = dto.FirstName,
                LastName = dto.LastName,
                Email = dto.Email,
                Phone = dto.Phone
            };

            var id = await _repo.AddAsync(contact);
            contact.Id = id;

            return CreatedAtAction(nameof(Add), new { id }, contact);
        }


        // DELETE api/contacts/5 - smazání kontaktu podle ID
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var deleted = await _repo.DeleteAsync(id);
            return deleted ? NoContent() : NotFound();
        }

        // PUT - editace kontaktu podle ID
        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, ContactUpdateDto dto)
        {
            if (id != dto.Id)
                return BadRequest("Id mismatch");

            var contact = new Contact
            {
                Id = dto.Id,
                FirstName = dto.FirstName,
                LastName = dto.LastName,
                Email = dto.Email,
                Phone = dto.Phone
            };

            var updated = await _repo.UpdateAsync(contact);

            return updated ? NoContent() : NotFound();
        }

        // GET api/contacts
        [HttpGet]
        public async Task<ActionResult<List<Contact>>> GetAll()
        {
            var contacts = await _repo.GetAllAsync();
            return Ok(contacts);
        }

    }
}
