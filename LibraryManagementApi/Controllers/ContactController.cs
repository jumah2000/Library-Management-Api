using LibraryManagementApi.Models;
using LibraryManagementApi.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace LibraryManagementApi.Controllers;

    [ApiController]
    [Route("api/[controller]")]
    public class ContactsController : ControllerBase
    {
        private readonly IContactRepository _repository;
        public ContactsController(IContactRepository repository)
        {
            _repository = repository;
        }
    
        // Get all contacts
        [HttpGet("Get-All-Contacts")]
        public async Task<IActionResult> GetAllContacts()
        {
            var contacts = await _repository.GetAllContacts();
            return Ok(contacts);
        }

        // GET contact by ID
        [HttpGet("Get-Contact-by-ID{id}")]
        public async Task<IActionResult> GetContactById(int id)
        {
            var contact = await _repository.GetContactById(id);
            return Ok(contact);
        }

        // Create Contact
        [HttpPost("Add-Contact")]
        public async Task<IActionResult> CreateContact(Contact contact)
        {
            var createdContact = await _repository.CreateContact(contact);
            return Ok(createdContact);
        }

        // Update Contact
        [HttpPut("Update-Contact{id}")]
        public async Task<IActionResult> UpdateContact(int id, Contact contact)
        {
            var updatedContact = await _repository.UpdateContact(id, contact);
            return Ok(updatedContact);
        }

        // Delete Contact
        [HttpDelete("Delete-Contact{id}")]
        public async Task<IActionResult> DeleteContact(int id)
        {
            var result = await _repository.DeleteContact(id);
            return Ok(result);
        }

        // Search Contact by name
        [HttpGet("Search-Contact-by-Name{name}")]
        public async Task<IActionResult> SearchContactsByName(string name)
        {
            var result = await _repository.SearchContactsByName(name);
            return Ok(result);
        }

        // Get Contact by Network
        [HttpGet("Get-Contact-by-Network{network}")]
        public async Task<IActionResult> GetContactsByNetwork(string network)
        {
            var result = await _repository.GetContactsByNetwork(network);
            return Ok(result);
        }
    }
