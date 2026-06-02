using LibraryManagementApi.Data;
using LibraryManagementApi.Models;
using Microsoft.EntityFrameworkCore;

namespace LibraryManagementApi.Repositories;

public class ContactRepository: IContactRepository
{
    
    private readonly ApplicationDbContext _dbContext;
    public ContactRepository(ApplicationDbContext dbContext) //constructor used to receive the database connection.
    {
        _dbContext = dbContext; //saves the incoming database connection inside _dbContext
    }
    
      // GET ALL CONTACTS
        public async Task<IEnumerable<Contact>> GetAllContacts()
        {
            var contacts = await _dbContext.Contacts.ToListAsync(); 
            return contacts;
        }

        // GET CONTACT BY ID
        public async Task<Contact?> GetContactById(int id)
        {
            var contact = await _dbContext.Contacts.FirstOrDefaultAsync(contact=> contact.Id == id); 
            if (contact== null) 
            {
                throw new Exception($"Contact with id {id} not found.");
            }
            return contact;
        }

        // CREATE CONTACT
        public async Task<Contact> CreateContact(Contact contact)
        {
            // Validate phone number length
            if (contact.Number.Length != 11)
            {
                throw new Exception("Phone number must be exactly 11 digits.");
            }

            // Check duplicate phone number
            bool phoneExists = await _dbContext.Contacts
                .AnyAsync(c => c.Number == contact.Number);
            if (phoneExists)
            {
                throw new Exception("Phone number already exists.");
            }
            
            // ✅ NEW NAME CHECK (ADD THIS)
            bool nameExists = await _dbContext.Contacts
                .AnyAsync(c => c.Name.ToLower() == contact.Name.ToLower());
            if (nameExists)
            {
                throw new Exception("A contact with this name already exists.");
            }

            // Determine Network
            contact.Network = GetNetwork(contact.Number);
            if (contact.Network == "Unknown")
            {
                throw new Exception("Invalid Nigerian network number.");
            }
            contact.CreatedAt = DateTime.Now;
            _dbContext.Contacts.Add(contact);
            await _dbContext.SaveChangesAsync();
            return contact;
        }

        // UPDATE CONTACT
        public async Task<Contact?> UpdateContact(int id, Contact contact)
        {
            var existingContact = await _dbContext.Contacts.FindAsync(id);
            if (existingContact == null)
            {
                throw new Exception($"Contact with id {id} does not exist.");
            }
            if (contact.Number.Length != 11)
            {
                throw new Exception("Phone number must be exactly 11 digits.");
            }

            bool phoneExists = await _dbContext.Contacts.AnyAsync(c =>
                c.Number == contact.Number && c.Id != id);
            if (phoneExists)
            {
                throw new Exception("Phone number already exists.");
            }

            existingContact.Name = contact.Name;
            existingContact.Number = contact.Number;
            existingContact.Network = GetNetwork(contact.Number);
            await _dbContext.SaveChangesAsync();
            return existingContact;
        }

        // DELETE CONTACT
        public async Task<string> DeleteContact(int id)
        {
            var contact = await _dbContext.Contacts.FindAsync(id);
            if (contact == null)
            {
                throw new Exception("Contact not found");
            }
            _dbContext.Contacts.Remove(contact);
            await _dbContext.SaveChangesAsync();
            return "Contact deleted successfully";
        }

        // SEARCH CONTACT BY NAME
        public async Task<IEnumerable<Contact>> SearchContactsByName(string name)
        {
            return await _dbContext.Contacts
                .Where(b => b.Name.ToLower().Contains(name.ToLower()))
                .ToListAsync();
            
        }
        // GET CONTACTS BY NETWORK
        public async Task<IEnumerable<Contact>> GetContactsByNetwork(string network)
        {
            return await _dbContext.Contacts
                .Where(c => c.Network.ToLower() == network.ToLower())
                .ToListAsync();
        }

        // NETWORK VALIDATION METHOD
        private string GetNetwork(string phoneNumber)
        {
            string prefix = phoneNumber.Substring(0, 4);

            string[] mtn = { "0803","0806","0703","0706", "0813","0816","0810","0814", "0903","0906","0913","0916" };
            
            string[] glo = { "0805","0807","0705","0815","0811","0905","0915" };
            
            string[] airtel = { "0802","0808","0708","0812","0902","0907", "0901","0912" };
            
            string[] etisalat = { "0809","0817","0818", "0908","0909" };
            
            if (mtn.Contains(prefix))
                return "MTN";
            if (glo.Contains(prefix))
                return "GLO";
            if (airtel.Contains(prefix))
                return "Airtel";
            if (etisalat.Contains(prefix))
                return "Etisalat";

            return "Unknown";
        }
 
}