using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using Phonebook.API.Data;
using Phonebook.API.DTOs;
using Phonebook.API.Models;

namespace Phonebook.API.Repositories
{
    public class ContactRepository : IContactRepository
    {
        private readonly PhonebookContext _db;

        public ContactRepository(PhonebookContext db)
        {
            _db = db;
        }

        // ── Read single ───────────────────────────────────────────────────────

        public Contact GetById(int id)
        {
            return _db.Contacts.Find(id);
        }

        // ── Read list (paged + filtered) ──────────────────────────────────────

        public (IList<Contact> contacts, int total) GetAll(
            int skip, int limit, string search, string letter)
        {
            IQueryable<Contact> query = _db.Contacts;

            if (!string.IsNullOrWhiteSpace(search))
            {
                var s = search.ToLower();
                query = query.Where(c =>
                    c.Name.ToLower().Contains(s) ||
                    c.PhoneNumber.ToLower().Contains(s));
            }

            if (!string.IsNullOrWhiteSpace(letter) && letter.Length == 1)
            {
                var l = letter.ToLower();
                query = query.Where(c => c.Name.ToLower().StartsWith(l));
            }

            int total = query.Count();

            var contacts = query
                .OrderByDescending(c => c.CreatedAt)
                .Skip(skip)
                .Take(limit)
                .ToList();

            return (contacts, total);
        }

        // ── Existence checks ─────────────────────────────────────────────────

        public bool ExistsByPhone(string phoneNumber, int? excludeId = null)
        {
            var q = _db.Contacts.Where(c => c.PhoneNumber == phoneNumber);
            if (excludeId.HasValue)
                q = q.Where(c => c.Id != excludeId.Value);
            return q.Any();
        }

        public bool ExistsByEmail(string email, int? excludeId = null)
        {
            if (string.IsNullOrWhiteSpace(email))
                return false;

            var q = _db.Contacts.Where(c => c.Email == email);
            if (excludeId.HasValue)
                q = q.Where(c => c.Id != excludeId.Value);
            return q.Any();
        }

        // ── Write ─────────────────────────────────────────────────────────────

        public Contact Create(ContactCreateRequest dto)
        {
            var contact = new Contact
            {
                Name        = dto.Name.Trim(),
                PhoneNumber = dto.PhoneNumber.Trim(),
                Email       = string.IsNullOrWhiteSpace(dto.Email)
                                  ? null
                                  : dto.Email.ToLower().Trim(),
                Address     = dto.Address,
                CreatedAt   = DateTime.UtcNow,
            };

            _db.Contacts.Add(contact);
            _db.SaveChanges();
            return contact;
        }

        public Contact Update(Contact contact, ContactUpdateRequest dto)
        {
            if (dto.Name != null)
                contact.Name = dto.Name.Trim();

            if (dto.PhoneNumber != null)
                contact.PhoneNumber = dto.PhoneNumber.Trim();

            if (dto.Email != null)
                contact.Email = string.IsNullOrWhiteSpace(dto.Email)
                    ? null
                    : dto.Email.ToLower().Trim();

            if (dto.Address != null)
                contact.Address = dto.Address;

            _db.SaveChanges();
            return contact;
        }

        public void Delete(Contact contact)
        {
            _db.Contacts.Remove(contact);
            _db.SaveChanges();
        }

        // ── Suggestions ───────────────────────────────────────────────────────

        public IList<string> GetNameSuggestions(string q, int limit = 10)
        {
            if (string.IsNullOrWhiteSpace(q))
                return new List<string>();

            var lower = q.ToLower();
            return _db.Contacts
                .Where(c => c.Name.ToLower().Contains(lower))
                .Select(c => c.Name)
                .Distinct()
                .OrderBy(n => n)
                .Take(limit)
                .ToList();
        }
    }
}
