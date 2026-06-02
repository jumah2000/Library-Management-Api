using LibraryManagementApi.Models;

namespace LibraryManagementApi.Repositories;

public interface IContactRepository
{
    Task<IEnumerable<Contact>> GetAllContacts();

    Task<Contact> GetContactById(int id);

    Task<Contact> CreateContact(Contact contact);

    Task<Contact> UpdateContact(int id, Contact contact);

    Task<string> DeleteContact(int id);

    Task<IEnumerable<Contact>> SearchContactsByName(string name);

    Task<IEnumerable<Contact>> GetContactsByNetwork(string network);
}
