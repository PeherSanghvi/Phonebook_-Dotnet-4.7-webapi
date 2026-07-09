using System.Collections.Generic;
using Phonebook.API.DTOs;
using Phonebook.API.Models;

namespace Phonebook.API.Repositories
{
    public interface IContactRepository
    {
        Contact GetById(int id);
        (IList<Contact> contacts, int total) GetAll(
            int skip, int limit, string search, string letter);
        bool ExistsByPhone(string phoneNumber, int? excludeId = null);
        bool ExistsByEmail(string email,       int? excludeId = null);
        Contact Create(ContactCreateRequest dto);
        Contact Update(Contact contact, ContactUpdateRequest dto);
        void Delete(Contact contact);
        IList<string> GetNameSuggestions(string q, int limit = 10);
    }
}
